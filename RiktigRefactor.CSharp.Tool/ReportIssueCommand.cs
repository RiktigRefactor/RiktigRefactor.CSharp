using System.Reflection;
using System.Runtime.InteropServices;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Prints a draft issue for a person or an AI agent to fill in and file; it sends nothing itself.</summary>
public static class ReportIssueCommand
{
    public const string ToolName = "riktig-cs";
    const string Repository = "RiktigRefactor/RiktigRefactor.CSharp";

    public static string CrashNotice(string version) => $"This is a bug in {ToolName} {version}. To report it, run: {ToolName} report-issue";

    /// <summary>The version of this tool, without the build metadata (such as the commit) that follows a <c>+</c>.</summary>
    public static string ToolVersion()
    {
        var informationalVersion = typeof(ReportIssueCommand).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            ?? typeof(ReportIssueCommand).Assembly.GetName().Version!.ToString();
        var metadataStart = informationalVersion.IndexOf('+', StringComparison.Ordinal);
        return metadataStart < 0 ? informationalVersion : informationalVersion[..metadataStart];
    }

    public static int Run(TextWriter standardOutput)
    {
        standardOutput.Write(Draft(ToolVersion(), RuntimeInformation.OSDescription, RuntimeInformation.FrameworkDescription));
        return RefactoringCommand.ExitSuccess;
    }

    public static string Draft(string version, string operatingSystem, string runtime)
        => $"""
            <!--
            Report a problem with {ToolName} {version} at
            https://github.com/{Repository}/issues/new/choose
            or file this text with:
            gh issue create --repo {Repository} --title "<one-line summary>" --body-file <this file>

            Before filing:
            - Cut the case down to a small standalone program that still shows the problem.
            - Leave out code you may not share.
            - AI agents: show the person the complete issue text, and file it only with their approval.
            -->

            ### What kind of problem

            <!-- Behavior change or wrong output, wrong or unhelpful refusal, or crash. -->

            ### Tool and environment

            {ToolName} {version}
            {operatingSystem}
            {runtime}

            ### Command or request

            ### Minimal input

            ### What happened

            ### What you expected

            """.ReplaceLineEndings("\n");
}
