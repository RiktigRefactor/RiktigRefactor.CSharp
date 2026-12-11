namespace RiktigRefactor.CSharp.Tool;

/// <summary>What a command is asked to do about a commit message.</summary>
public enum CommitRequest
{
    None,
    /// <summary>Include the generated commit message in the result.</summary>
    MessageOnly,
    /// <summary>Apply the change, then commit it with the generated message.</summary>
    Commit,
}
