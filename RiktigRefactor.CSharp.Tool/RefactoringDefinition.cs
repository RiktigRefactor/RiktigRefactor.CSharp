namespace RiktigRefactor.CSharp.Tool;

/// <summary>What the command line and the MCP server need to offer and run one refactoring.</summary>
/// <param name="Name">The command's name, such as <c>extract-method</c>.</param>
/// <param name="Summary">What it does.</param>
/// <param name="UseWhen">When to use it, completing "Use it when".</param>
/// <param name="LocationMustCover">What the location must cover.</param>
/// <param name="Options">The refactoring's own options.</param>
/// <param name="Prepare">Takes the arguments from a request.</param>
public record RefactoringDefinition(
    string Name,
    LocationKind Location,
    string Summary,
    string UseWhen,
    string LocationMustCover,
    string Preconditions,
    IReadOnlyList<string> CommonRefusals,
    IReadOnlyList<RefactoringOption> Options,
    Func<ResolvedRequest, RunnableRefactoring> Prepare)
{
    public const string Experimental = "experimental";

    public const string AllowCallerInfoChanges = "allowCallerInfoChanges";

    /// <summary>Gets whether it has been shown to keep behavior, so that it runs without the option <c>experimental</c>.</summary>
    public bool IsProven { get; init; }

    /// <summary>Gets the name of the MCP tool.</summary>
    public string ToolName => this.Name.Replace('-', '_');

    /// <summary>Gets the refactoring's own options and the ones that every refactoring takes.</summary>
    public IReadOnlyList<RefactoringOption> AllOptions
    {
        get
        {
            List<RefactoringOption> options = [.. this.Options];
            if (this.Name != "rename")
            {
                options.Add(new(AllowCallerInfoChanges, OptionKind.Boolean, "Make the change, with a warning at each affected call, even if a [CallerFilePath], [CallerMemberName] or [CallerArgumentExpression] value would change."));
            }

            var experimental = this.IsProven ? "Allow experimental refactorings; this one is not experimental, so it makes no difference." : "Must be true: the refactoring is experimental.";
            options.Add(new(Experimental, OptionKind.Boolean, experimental));
            return options;
        }
    }
}
