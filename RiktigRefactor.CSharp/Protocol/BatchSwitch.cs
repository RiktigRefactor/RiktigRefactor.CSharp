namespace RiktigRefactor.CSharp.Protocol;

/// <summary>
/// The one switch for batch mode, which is off for users until actions that affect each other are handled reliably:
/// no `batch` command, no MCP tool, and no explanations of its codes. The implementation and its tests stay.
/// What is missing is in the specification's TODO.md.
/// </summary>
public static class BatchSwitch
{
    public const string OffMessage = "`batch` is switched off for now: run the refactorings one at a time. Nothing was changed.";

    public static bool IsOn => false;

    /// <summary>Gets the codes that only batch mode gives.</summary>
    public static IReadOnlyList<string> CodesOfBatch { get; } = [RefusalCodes.BatchEditsOverlap, RefusalCodes.BatchSemanticConflict, RefusalCodes.CommitUnsupportedForBatch];
}
