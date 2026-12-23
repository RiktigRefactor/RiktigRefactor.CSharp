using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ChainExclusiveIfs;
using RiktigRefactor.CSharp.ConsolidateConditionalFragments;
using RiktigRefactor.CSharp.ExtractIife;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.JoinNestedIfs;
using RiktigRefactor.CSharp.MoveStatementIntoBranches;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.SplitAndCondition;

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
    const string WidenAccessibility = "--widen-accessibility";
    const string CreateTarget = "--create-target";

    const string CallTwice = """
            static int Twice(int x) => 2 * x;
            static void Main() { var count = 1; Console.WriteLine(/*@a*/Twice(count)); }
        """;

    const string CallTwiceSelected = """
            static int Twice(int x) => 2 * x;
            static void Main() { var count = 1; Console.WriteLine(/*[a*/Twice(count)/*]a*/); }
        """;

    /// <summary>Gets the argument of the attack in the example of the brief.</summary>
    public required string ExampleArgument { get; init; }

    /// <summary>Gets the members of the class in the example of the brief, with the place of the attack marked.</summary>
    public required string ExampleMembers { get; init; }

    /// <summary>Gets what the marker of a cursor stands directly before.</summary>
    public string CursorIsBefore { get; init; } = "the name to put the cursor on";

    /// <summary>Gets the other pages of the specification that its page relies on or refers to.</summary>
    public IReadOnlyList<string> RelatedSpecPages { get; init; } = [];

    public IEnumerable<string> SpecPages => [SpecPage, .. RelatedSpecPages];

    public static AttackedRefactoring Rename { get; } = new(
        "Rename",
        "Rename",
        "rename.md",
        "rename --at LINE:COLUMN --new-name NAME",
        "the new name",
        AttacksSelections: false,
        [],
        (solution, document, attack, cancellationToken) => RenameRefactoring.RenameAsync(solution, document, attack.Place.Start, attack.Argument, cancellationToken))
    {
        ExampleArgument = "Renamed",
        ExampleMembers = CallTwice,
    };

    public static AttackedRefactoring ExtractIife { get; } = new(
        "ExtractIife",
        "Extract Non-capturing Lambda / IIFE",
        "extract-iife.md",
        "extract-iife --from LINE:COLUMN --to LINE:COLUMN",
        "`-`, as it takes none",
        AttacksSelections: true,
        [AllowCallerInfoChanges],
        (solution, document, attack, cancellationToken) => ExtractIifeRefactoring.ExtractAsync(
            solution,
            document,
            TextSpan.FromBounds(attack.Place.Start, attack.Place.End),
            attack.Has(AllowCallerInfoChanges),
            cancellationToken))
    {
        ExampleArgument = "-",
        ExampleMembers = CallTwiceSelected,
    };

    public static AttackedRefactoring ExtractMethod { get; } = new(
        "ExtractMethod",
        "Extract Method",
        "extract-method.md",
        "extract-method --from LINE:COLUMN --to LINE:COLUMN --new-name NAME",
        "the name of the new method",
        AttacksSelections: true,
        [AllowCallerInfoChanges],
        (solution, document, attack, cancellationToken) => ExtractMethodRefactoring.ExtractAsync(
            solution,
            document,
            TextSpan.FromBounds(attack.Place.Start, attack.Place.End),
            attack.Argument,
            attack.Has(AllowCallerInfoChanges),
            cancellationToken))
    {
        ExampleArgument = "Renamed",
        ExampleMembers = CallTwiceSelected,
    };

    public static AttackedRefactoring MoveStaticMember { get; } = new(
        "MoveStaticMember",
        "Move Static Member",
        "move-static-member.md",
        "move-static-member --at LINE:COLUMN --target TYPE",
        "the namespace-qualified name of the type to move to",
        AttacksSelections: false,
        [WidenAccessibility, CreateTarget, AllowCallerInfoChanges],
        (solution, document, attack, cancellationToken) => MoveStaticMemberRefactoring.MoveAsync(
            solution,
            document,
            attack.Place.Start,
            attack.Argument,
            attack.Has(WidenAccessibility),
            attack.Has(CreateTarget),
            attack.Has(AllowCallerInfoChanges),
            cancellationToken))
    {
        ExampleArgument = "Q",
        ExampleMembers = CallTwice,
    };

    public static AttackedRefactoring SplitAndCondition { get; } = new(
        "SplitAndCondition",
        "Split And-Condition",
        "split-and-condition.md",
        "split-and-condition --at LINE:COLUMN --experimental",
        "`-`, as it takes none",
        AttacksSelections: false,
        [AllowCallerInfoChanges],
        AtCursor(SplitAndConditionRefactoring.SplitAsync))
    {
        ExampleArgument = "-",
        ExampleMembers = """
                static void Main()
                {
                    var count = 1;
                    /*@a*/if (count > 0 && count < 9)
                    {
                        Console.WriteLine(count);
                    }
                }
            """.ReplaceLineEndings("\n"),
        CursorIsBefore = "the `if`",
        RelatedSpecPages = ["join-nested-ifs.md"],
    };

    public static AttackedRefactoring JoinNestedIfs { get; } = new(
        "JoinNestedIfs",
        "Join Nested Ifs",
        "join-nested-ifs.md",
        "join-nested-ifs --at LINE:COLUMN --experimental",
        "`-`, as it takes none",
        AttacksSelections: false,
        [AllowCallerInfoChanges],
        AtCursor(JoinNestedIfsRefactoring.JoinAsync))
    {
        ExampleArgument = "-",
        ExampleMembers = """
                static void Main()
                {
                    var count = 1;
                    /*@a*/if (count > 0)
                    {
                        if (count < 9)
                        {
                            Console.WriteLine(count);
                        }
                    }
                }
            """.ReplaceLineEndings("\n"),
        CursorIsBefore = "the `if`",
        RelatedSpecPages = ["split-and-condition.md"],
    };

    public static AttackedRefactoring ChainExclusiveIfs { get; } = new(
        "ChainExclusiveIfs",
        "Chain Exclusive Ifs",
        "chain-exclusive-ifs.md",
        "chain-exclusive-ifs --at LINE:COLUMN --experimental",
        "`-`, as it takes none",
        AttacksSelections: false,
        [],
        AtCursor(ChainExclusiveIfsRefactoring.ChainAsync))
    {
        ExampleArgument = "-",
        ExampleMembers = """
                static void Main()
                {
                    var count = 1;
                    /*@a*/if (count == 1)
                    {
                        Console.WriteLine("one");
                    }
                    if (count == 2)
                    {
                        Console.WriteLine("two");
                    }
                }
            """.ReplaceLineEndings("\n"),
        CursorIsBefore = "the `if`",
    };

    public static AttackedRefactoring ConsolidateDuplicateConditionalFragments { get; } = new(
        "ConsolidateDuplicateConditionalFragments",
        "Consolidate Duplicate Conditional Fragments",
        "consolidate-duplicate-conditional-fragments.md",
        "consolidate-duplicate-conditional-fragments --at LINE:COLUMN --experimental",
        "`-`, as it takes none",
        AttacksSelections: false,
        [AllowCallerInfoChanges],
        AtCursor(ConsolidateConditionalFragmentsRefactoring.ConsolidateAsync))
    {
        ExampleArgument = "-",
        ExampleMembers = """
                static void Main()
                {
                    var count = 1;
                    /*@a*/if (count > 0)
                    {
                        count += 1;
                        Console.WriteLine(count);
                    }
                    else
                    {
                        count -= 1;
                        Console.WriteLine(count);
                    }
                }
            """.ReplaceLineEndings("\n"),
        CursorIsBefore = "the `if`",
        RelatedSpecPages = ["move-statement-into-branches.md"],
    };

    public static AttackedRefactoring MoveStatementIntoBranches { get; } = new(
        "MoveStatementIntoBranches",
        "Move Statement into Branches",
        "move-statement-into-branches.md",
        "move-statement-into-branches --at LINE:COLUMN --experimental",
        "`-`, as it takes none",
        AttacksSelections: false,
        [AllowCallerInfoChanges],
        AtCursor(MoveStatementIntoBranchesRefactoring.MoveAsync))
    {
        ExampleArgument = "-",
        ExampleMembers = """
                static void Main()
                {
                    var count = 1;
                    if (count > 0)
                    {
                        count += 1;
                    }
                    else
                    {
                        count -= 1;
                    }
                    /*@a*/Console.WriteLine(count);
                }
            """.ReplaceLineEndings("\n"),
        CursorIsBefore = "the statement to move",
        RelatedSpecPages = ["consolidate-duplicate-conditional-fragments.md"],
    };

    public static IReadOnlyList<AttackedRefactoring> All { get; } =
    [
        Rename,
        ExtractIife,
        ExtractMethod,
        MoveStaticMember,
        SplitAndCondition,
        JoinNestedIfs,
        ChainExclusiveIfs,
        ConsolidateDuplicateConditionalFragments,
        MoveStatementIntoBranches,
    ];

    static Func<Solution, DocumentId, Attack, CancellationToken, Task<RefactoringResult>> AtCursor(
        Func<Solution, DocumentId, int, bool, CancellationToken, Task<RefactoringResult>> refactorAsync)
        => (solution, document, attack, cancellationToken) => refactorAsync(solution, document, attack.Place.Start, attack.Has(AllowCallerInfoChanges), cancellationToken);
}
