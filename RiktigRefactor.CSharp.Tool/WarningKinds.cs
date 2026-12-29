using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>The kind of every code in <see cref="WarningCodes"/>.</summary>
public static class WarningKinds
{
    public static IReadOnlyList<WarningKind> All { get; } =
    [
        new(WarningCodes.AccessibilityWidened, false),
        new(WarningCodes.CallerInfoChanged, false, "allowCallerInfoChanges"),
        new(WarningCodes.CommentLost, false),
        new(WarningCodes.CommitFailed, false),
        new(WarningCodes.DynamicAccess, true, "allowDynamicAccess"),
        new(WarningCodes.EvaluationOrderChanged, false, "allowEvaluationOrderChanges"),
        new(WarningCodes.FewerEvaluations, false, "allowFewerEvaluations"),
        new(WarningCodes.FrameworkMayUse, true),
        new(WarningCodes.NameTextChanged, false, "allowNameTextChanges"),
        new(WarningCodes.SimilarExpressionLeft, false),
        new(WarningCodes.StringMatchesOldName, true),
        new(WarningCodes.TargetCreated, false),
        new(WarningCodes.ToolMayReadComment, false),
        new(WarningCodes.VisibleOutsideWorkspace, true),
    ];

    public static WarningKind Of(string code) => All.Single(kind => kind.Code == code);
}
