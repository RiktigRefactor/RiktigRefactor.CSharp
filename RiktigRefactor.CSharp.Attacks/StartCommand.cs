using System.Diagnostics;

namespace RiktigRefactor.CSharp.Attacks;

/// <summary>Prepares a pass: freezes the tool and the checker, copies the specification, and writes the brief for the attacker.</summary>
public static class StartCommand
{
    static readonly string[] SpecificationPages = ["README.md", "correctness-and-refusal-principles.md", "behavior-change-hazards.md", "limitations.md"];

    /// <returns>0 if the directory is ready, and 2 if it can't be made.</returns>
    public static async Task<int> RunAsync(AttackedRefactoring refactoring, PassDirectory pass, string repository, string specification, TextWriter output, CancellationToken cancellationToken)
    {
        if (FindProblem(refactoring, pass, repository, specification) is { } problem)
        {
            await output.WriteLineAsync(problem, cancellationToken).ConfigureAwait(false);
            return 2;
        }

        foreach (var (project, target) in new[] { ("RiktigRefactor.CSharp.Tool", pass.Tool), ("RiktigRefactor.CSharp.Attacks", pass.Checker) })
        {
            if (!await PublishAsync(Path.Combine(repository, project), target, output, cancellationToken).ConfigureAwait(false))
            {
                return 2;
            }
        }

        CopySpecification(refactoring, specification, pass.Specification);
        Directory.CreateDirectory(pass.Programs(refactoring));
        var hazards = await File.ReadAllTextAsync(Path.Combine(repository, "docs", "hazards.md"), cancellationToken).ConfigureAwait(false);
        await File.WriteAllTextAsync(pass.Brief, Brief.Write(refactoring, pass, PassHistory.WhatHeld(hazards, refactoring.Title), ReadIdeas(refactoring, repository)), cancellationToken).ConfigureAwait(false);
        await output.WriteLineAsync($"Give {pass.Brief} to a fresh agent, and nothing else.", cancellationToken).ConfigureAwait(false);
        return 0;
    }

    static string? FindProblem(AttackedRefactoring refactoring, PassDirectory pass, string repository, string specification)
    {
        if (Directory.Exists(pass.Path) && Directory.EnumerateFileSystemEntries(pass.Path).Any())
        {
            return $"{pass.Path} is not empty.";
        }

        var fromRepository = Path.GetRelativePath(repository, Path.GetFullPath(pass.Path));
        if (!Path.IsPathRooted(fromRepository) && fromRepository.Split(Path.DirectorySeparatorChar)[0] != "..")
        {
            return $"{pass.Path} is in the repo, which the attacker must not read.";
        }

        var missing = refactoring.SpecPages.Select(page => Path.Combine(specification, "refactorings", page)).FirstOrDefault(page => !File.Exists(page));
        return missing is null ? null : $"{missing} does not exist; pass the directory of the specification with `--spec`.";
    }

    static string ReadIdeas(AttackedRefactoring refactoring, string repository)
    {
        var file = Path.Combine(repository, "docs", "attack-ideas", refactoring.Name + ".md");
        return File.Exists(file) ? string.Join('\n', File.ReadAllLines(file).Skip(1)).Trim() : "None are recorded.";
    }

    static void CopySpecification(AttackedRefactoring refactoring, string specification, string target)
    {
        Directory.CreateDirectory(Path.Combine(target, "refactorings"));
        foreach (var page in SpecificationPages.Concat(refactoring.SpecPages.Select(page => Path.Combine("refactorings", page))))
        {
            File.Copy(Path.Combine(specification, page), Path.Combine(target, page));
        }
    }

    static async Task<bool> PublishAsync(string project, string target, TextWriter output, CancellationToken cancellationToken)
    {
        await output.WriteLineAsync($"Publishing {Path.GetFileName(project)}.", cancellationToken).ConfigureAwait(false);
        using var publish = Process.Start(new ProcessStartInfo("dotnet", ["publish", project, "--configuration", "Release", "--output", target, "--nologo", "--verbosity", "quiet"]) { RedirectStandardOutput = true })!;
        var log = await publish.StandardOutput.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        await publish.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
        if (publish.ExitCode != 0)
        {
            await output.WriteLineAsync(log, cancellationToken).ConfigureAwait(false);
        }

        return publish.ExitCode == 0;
    }
}
