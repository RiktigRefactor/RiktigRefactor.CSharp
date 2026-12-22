using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ExtractIife;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;

namespace RiktigRefactor.CSharp.Attacks;

/// <summary>A refactoring that adversarial passes attack, and what an attacker needs to know to use it.</summary>
/// <param name="Name">The name of its directory in the corpus.</param>
/// <param name="Title">Its name in the specification and in <c>docs/hazards.md</c>.</param>
/// <param name="SpecPage">Its page in the <c>refactorings</c> directory of the specification.</param>
/// <param name="CommandLine">How to use it from the command line.</param>
/// <param name="Argument">What the argument of an attack is.</param>
/// <param name="AttacksSelections">True if it takes a selection, false if it takes a cursor.</param>
/// <param name="Options">The options an attack can have.</param>
public record AttackedRefactoring(
    string Name,
    string Title,
    string SpecPage,
    string CommandLine,
    string Argument,
    bool AttacksSelections,
    IReadOnlyList<string> Options,
    Func<Solution, DocumentId, Attack, CancellationToken, Task<RefactoringResult>> RefactorAsync)
{
    const string AllowCallerInfoChanges = "--allow-caller-info-changes";
    const string AllowDelegateIdentityChanges = "--allow-delegate-identity-changes";
    const string WidenAccessibility = "--widen-accessibility";
    const string CreateTarget = "--create-target";

    public static AttackedRefactoring Rename { get; } = new(
        "Rename",
        "Rename",
        "rename.md",
        "rename --at LINE:COLUMN --new-name NAME",
        "the new name",
        AttacksSelections: false,
        [],
        (solution, document, attack, cancellationToken) => RenameRefactoring.RenameAsync(solution, document, attack.Place.Start, attack.Argument, cancellationToken));

    public static AttackedRefactoring ExtractIife { get; } = new(
        "ExtractIife",
        "Extract Non-capturing Lambda / IIFE",
        "extract-iife.md",
        "extract-iife --from LINE:COLUMN --to LINE:COLUMN",
        "`-`, as it takes none",
        AttacksSelections: true,
        [AllowCallerInfoChanges, AllowDelegateIdentityChanges],
        (solution, document, attack, cancellationToken) => ExtractIifeRefactoring.ExtractAsync(
            solution,
            document,
            TextSpan.FromBounds(attack.Place.Start, attack.Place.End),
            attack.Has(AllowCallerInfoChanges),
            attack.Has(AllowDelegateIdentityChanges),
            cancellationToken));

    public static AttackedRefactoring ExtractMethod { get; } = new(
        "ExtractMethod",
        "Extract Method",
        "extract-method.md",
        "extract-method --from LINE:COLUMN --to LINE:COLUMN --new-name NAME",
        "the name of the new method",
        AttacksSelections: true,
        [AllowCallerInfoChanges, AllowDelegateIdentityChanges],
        (solution, document, attack, cancellationToken) => ExtractMethodRefactoring.ExtractAsync(
            solution,
            document,
            TextSpan.FromBounds(attack.Place.Start, attack.Place.End),
            attack.Argument,
            attack.Has(AllowCallerInfoChanges),
            attack.Has(AllowDelegateIdentityChanges),
            cancellationToken));

    public static AttackedRefactoring MoveStaticMember { get; } = new(
        "MoveStaticMember",
        "Move static member",
        "move-static-member.md",
        "move-static-member --at LINE:COLUMN --target TYPE",
        "the namespace-qualified name of the type to move to",
        AttacksSelections: false,
        [WidenAccessibility, CreateTarget, AllowCallerInfoChanges, AllowDelegateIdentityChanges],
        (solution, document, attack, cancellationToken) => MoveStaticMemberRefactoring.MoveAsync(
            solution,
            document,
            attack.Place.Start,
            attack.Argument,
            attack.Has(WidenAccessibility),
            attack.Has(CreateTarget),
            attack.Has(AllowCallerInfoChanges),
            attack.Has(AllowDelegateIdentityChanges),
            cancellationToken));

    public static IReadOnlyList<AttackedRefactoring> All { get; } = [Rename, ExtractIife, ExtractMethod, MoveStaticMember];
}
