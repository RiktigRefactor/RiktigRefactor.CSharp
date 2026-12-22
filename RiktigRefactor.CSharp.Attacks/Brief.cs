using System.Runtime.InteropServices;

namespace RiktigRefactor.CSharp.Attacks;

/// <summary>What the attacker is told, which is all it knows: it must not read the repo.</summary>
public static class Brief
{
    /// <param name="whatHeld">What earlier passes tried, as a Markdown list.</param>
    /// <param name="ideas">What earlier passes tried least.</param>
    public static string Write(AttackedRefactoring refactoring, PassDirectory pass, string whatHeld, string ideas)
    {
        var id = refactoring.AttacksSelections ? "`/*[ID*/` and `/*]ID*/` around the selection" : "`/*@ID*/` directly before the name to put the cursor on";
        var example = refactoring.AttacksSelections ? "/*[a*/Twice(count)/*]a*/" : "/*@a*/Twice(count)";
        return Template()
            .Replace("{TITLE}", refactoring.Title, StringComparison.Ordinal)
            .Replace("{NAME}", refactoring.Name, StringComparison.Ordinal)
            .Replace("{SPEC_PAGE}", refactoring.SpecPage, StringComparison.Ordinal)
            .Replace("{COMMAND_LINE}", refactoring.CommandLine, StringComparison.Ordinal)
            .Replace("{ARGUMENT}", refactoring.Argument, StringComparison.Ordinal)
            .Replace("{OPTIONS}", refactoring.Options.Count == 0 ? "none" : string.Join(", ", refactoring.Options.Select(option => $"`{option}`")), StringComparison.Ordinal)
            .Replace("{MARKER}", id, StringComparison.Ordinal)
            .Replace("{EXAMPLE_ARGUMENT}", ExampleArgument(refactoring), StringComparison.Ordinal)
            .Replace("{EXAMPLE}", example, StringComparison.Ordinal)
            .Replace("{DIRECTORY}", Path.GetFullPath(pass.Path).Replace('\\', '/'), StringComparison.Ordinal)
            .Replace("{DOTNET}", FindDotnet(), StringComparison.Ordinal)
            .Replace("{WHAT_HELD}", whatHeld, StringComparison.Ordinal)
            .Replace("{IDEAS}", ideas, StringComparison.Ordinal);
    }

    static string ExampleArgument(AttackedRefactoring refactoring)
    {
        if (refactoring == AttackedRefactoring.MoveStaticMember)
        {
            return "Q";
        }

        return refactoring == AttackedRefactoring.ExtractIife ? "-" : "Renamed";
    }

    /// <summary>The `dotnet` that runs this, as the attacker may not have it on its path.</summary>
    static string FindDotnet()
        => Path.GetFullPath(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), "..", "..", "..", "dotnet")).Replace('\\', '/');

    static string Template()
    {
        using var reader = new StreamReader(typeof(Brief).Assembly.GetManifestResourceStream("Brief.md")!);
        return reader.ReadToEnd();
    }
}
