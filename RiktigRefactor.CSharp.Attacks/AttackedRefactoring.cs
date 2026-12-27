using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ChainExclusiveIfs;
using RiktigRefactor.CSharp.ConsolidateConditionalFragments;
using RiktigRefactor.CSharp.ConvertToInstanceMethod;
using RiktigRefactor.CSharp.ExtractConstant;
using RiktigRefactor.CSharp.ExtractIife;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.ExtractObjectFromArguments;
using RiktigRefactor.CSharp.ExtractVariable;
using RiktigRefactor.CSharp.InlineFunction;
using RiktigRefactor.CSharp.InlineVariable;
using RiktigRefactor.CSharp.IntroduceEmptyConditional;
using RiktigRefactor.CSharp.IntroduceGuardClause;
using RiktigRefactor.CSharp.IntroduceParameter;
using RiktigRefactor.CSharp.JoinNestedIfs;
using RiktigRefactor.CSharp.MakeMethodStatic;
using RiktigRefactor.CSharp.MoveStatementIntoBranches;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.RemoveDeadAssignment;
using RiktigRefactor.CSharp.RemoveUnusedReturnedValue;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.ReplaceConditionWithKnownValue;
using RiktigRefactor.CSharp.ReplaceDuplicateMethod;
using RiktigRefactor.CSharp.ReplaceParameterWithValue;
using RiktigRefactor.CSharp.ReturnFromEachBranch;
using RiktigRefactor.CSharp.SimplifyConstantCondition;
using RiktigRefactor.CSharp.SplitAndCondition;
using RiktigRefactor.CSharp.SplitVariable;
using RiktigRefactor.CSharp.UnrollLoop;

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
    const string InlineAll = "--inline-all";
    const string AllowDynamicAccess = "--allow-dynamic-access";
    const string AllowNameTextChanges = "--allow-name-text-changes";
    const string AllowCallerInfoChanges = "--allow-caller-info-changes";
    const string AllOccurrences = "--all";
    const string AllowFewerEvaluations = "--allow-fewer-evaluations";
    const string WidenAccessibility = "--widen-accessibility";
    const string CreateTarget = "--create-target";
    const string AllowEvaluationOrderChanges = "--allow-evaluation-order-changes";
    const string UseDefaultValue = "--use-default-value";
    const string NoArgument = "`-`, as it takes none";

    /// <summary>The list of refactorings, for one that has no page of its own yet.</summary>
    const string NoPage = "README.md";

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
        [AllowDynamicAccess, AllowNameTextChanges],
        (solution, document, attack, cancellationToken) => RenameRefactoring.RenameAsync(solution, document, attack.Place.Start, attack.Argument, attack.Has(AllowDynamicAccess), attack.Has(AllowNameTextChanges), cancellationToken: cancellationToken))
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

    public static AttackedRefactoring ExtractVariable { get; } = ForStatements(
        "ExtractVariable",
        "Extract Variable",
        "extract-variable.md",
        "extract-variable --from LINE:COLUMN --to LINE:COLUMN --new-name NAME",
        "the name of the new variable",
        "Added",
        "var count = 1; Console.WriteLine(/*[a*/count + 1/*]a*/);",
        (solution, document, attack, cancellationToken) => ExtractVariableRefactoring.ExtractAsync(
            solution,
            document,
            SelectionOf(attack),
            attack.Argument,
            experimental: true,
            attack.Has(AllowCallerInfoChanges),
            new OccurrenceOptions(All: attack.Has(AllOccurrences), AllowFewerEvaluations: attack.Has(AllowFewerEvaluations)),
            cancellationToken),
        AllOccurrences,
        AllowFewerEvaluations);

    public static AttackedRefactoring InlineVariable { get; } = ForStatements(
        "InlineVariable",
        "Inline Variable",
        NoPage,
        "inline-variable --at LINE:COLUMN",
        NoArgument,
        "-",
        "var /*@a*/count = 1;\n        Console.WriteLine(count + 1);",
        AtCursor(InlineVariableRefactoring.InlineAsync));

    public static AttackedRefactoring ExtractConstant { get; } = ForStatements(
        "ExtractConstant",
        "Extract Constant",
        "extract-constant.md",
        "extract-constant --from LINE:COLUMN --to LINE:COLUMN --new-name NAME",
        "the name of the constant",
        "Added",
        "Console.WriteLine(/*[a*/1/*]a*/);",
        (solution, document, attack, cancellationToken) => ExtractConstantRefactoring.ExtractAsync(solution, document, SelectionOf(attack), attack.Argument, null, experimental: true, attack.Has(AllowCallerInfoChanges), cancellationToken));

    public static AttackedRefactoring RemoveDeadAssignment { get; } = ForStatements(
        "RemoveDeadAssignment",
        "Remove Dead Assignment",
        NoPage,
        "remove-dead-assignment --at LINE:COLUMN",
        NoArgument,
        "-",
        "var count = 1;\n        /*@a*/count = 2;\n        count = 3;\n        Console.WriteLine(count);",
        AtCursor(RemoveDeadAssignmentRefactoring.RemoveAsync));

    public static AttackedRefactoring IntroduceGuardClause { get; } = ForStatements(
        "IntroduceGuardClause",
        "Introduce Guard Clause",
        NoPage,
        "introduce-guard-clause --at LINE:COLUMN",
        NoArgument,
        "-",
        "var count = 1;\n        /*@a*/if (count > 0)\n        {\n            Console.WriteLine(count);\n        }",
        AtCursor(IntroduceGuardClauseRefactoring.IntroduceAsync));

    public static AttackedRefactoring UnrollLoop { get; } = ForStatements(
        "UnrollLoop",
        "Unroll Loop",
        "unroll-loop.md",
        "unroll-loop --at LINE:COLUMN",
        NoArgument,
        "-",
        "/*@a*/for (var i = 0; i < 2; i++)\n        {\n            Console.WriteLine(i);\n        }",
        AtCursor(UnrollLoopRefactoring.UnrollAsync));

    public static AttackedRefactoring IntroduceEmptyConditional { get; } = ForStatements(
        "IntroduceEmptyConditional",
        "Introduce Empty Conditional",
        "introduce-empty-conditional.md",
        "introduce-empty-conditional --at LINE:COLUMN --condition CONDITION",
        "the condition",
        "count == 1",
        "var count = 1; Console.WriteLine();\n        /*@a*/Console.WriteLine(count);",
        (solution, document, attack, cancellationToken) => IntroduceEmptyConditionalRefactoring.IntroduceAsync(solution, document, attack.Place.Start, attack.Argument, experimental: true, cancellationToken));

    public static AttackedRefactoring ReplaceConditionWithKnownValue { get; } = ForStatements(
        "ReplaceConditionWithKnownValue",
        "Replace Condition with Known Value",
        "replace-condition-with-known-value.md",
        "replace-condition-with-known-value --from LINE:COLUMN --to LINE:COLUMN",
        NoArgument,
        "-",
        "var count = 1; if (count == 1) { Console.WriteLine(/*[a*/count != 1/*]a*/); }",
        (solution, document, attack, cancellationToken) => ReplaceConditionWithKnownValueRefactoring.ReplaceAsync(solution, document, SelectionOf(attack), experimental: true, attack.Has(AllowCallerInfoChanges), cancellationToken));

    public static AttackedRefactoring SimplifyConstantCondition { get; } = ForStatements(
        "SimplifyConstantCondition",
        "Simplify Constant Condition",
        "simplify-constant-condition.md",
        "simplify-constant-condition --at LINE:COLUMN",
        NoArgument,
        "-",
        "/*@a*/if (1 == 2)\n        {\n            Console.WriteLine(1);\n        }\n        else\n        {\n            Console.WriteLine(2);\n        }",
        AtCursor(SimplifyConstantConditionRefactoring.SimplifyAsync));

    public static AttackedRefactoring SplitVariable { get; } = ForStatements(
        "SplitVariable",
        "Split Variable",
        "split-variable.md",
        "split-variable --at LINE:COLUMN --new-name NAME",
        "the name of the new variable",
        "Added",
        "var count = 1;\n        Console.WriteLine(count);\n        /*@a*/count = 2;\n        Console.WriteLine(count);",
        (solution, document, attack, cancellationToken) => SplitVariableRefactoring.SplitAsync(solution, document, attack.Place.Start, attack.Argument, experimental: true, cancellationToken));

    public static AttackedRefactoring ReturnFromEachBranch { get; } = ForMembers(
        "ReturnFromEachBranch",
        "Return from Each Branch",
        "return-from-each-branch.md",
        "return-from-each-branch --at LINE:COLUMN",
        NoArgument,
        "-",
        """
            static string Size(int x)
            {
                string size;
                /*@a*/if (x > 1)
                {
                    size = "big";
                }
                else
                {
                    size = "small";
                }

                return size;
            }

            static void Main() => Console.WriteLine(Size(1));
        """,
        AtCursor(ReturnFromEachBranchRefactoring.ReturnAsync));

    public static AttackedRefactoring InlineFunction { get; } = new(
        "InlineFunction",
        "Inline Function",
        "inline-function.md",
        "inline-function --at LINE:COLUMN [--new-local-name OLD=NEW]",
        "`-`, or new names for variables of the method as `OLD=NEW,OLD=NEW`",
        AttacksSelections: false,
        [InlineAll, AllowCallerInfoChanges],
        (solution, document, attack, cancellationToken) => InlineFunctionRefactoring.InlineAsync(
            solution,
            document,
            attack.Place.Start,
            attack.Has(InlineAll),
            attack.Argument == "-" ? [] : attack.Argument.Split(',').Select(pair => pair.Split('=')).ToDictionary(pair => pair[0], pair => pair[1]),
            experimental: true,
            attack.Has(AllowCallerInfoChanges),
            cancellationToken))
    {
        ExampleArgument = "-",
        ExampleMembers = CallTwice,
    };

    public static AttackedRefactoring ReplaceParameterWithValue { get; } = ForMembers(
        "ReplaceParameterWithValue",
        "Replace Parameter with Value",
        "replace-parameter-with-value.md",
        "replace-parameter-with-value --at LINE:COLUMN",
        NoArgument,
        "-",
        """
            static int Twice(int /*@a*/x) => 2 * x;
            static void Main() { Console.WriteLine(Twice(3)); }
        """,
        AtCursor(ReplaceParameterWithValueRefactoring.ReplaceAsync));

    public static AttackedRefactoring IntroduceParameter { get; } = ForMembers(
        "IntroduceParameter",
        "Introduce Parameter",
        "introduce-parameter.md",
        "introduce-parameter --from LINE:COLUMN --to LINE:COLUMN --new-name NAME",
        "the name of the new parameter",
        "Added",
        """
            static int Twice(int x) => /*[a*/2/*]a*/ * x;
            static void Main() { Console.WriteLine(Twice(3)); }
        """,
        (solution, document, attack, cancellationToken) => IntroduceParameterRefactoring.IntroduceAsync(
            solution,
            document,
            SelectionOf(attack),
            attack.Argument,
            attack.Has(UseDefaultValue),
            experimental: true,
            attack.Has(AllowCallerInfoChanges),
            cancellationToken),
        UseDefaultValue);

    public static AttackedRefactoring RemoveUnusedReturnedValue { get; } = ForMembers(
        "RemoveUnusedReturnedValue",
        "Remove Unused Returned Value",
        "remove-unused-returned-value.md",
        "remove-unused-returned-value --at LINE:COLUMN",
        NoArgument,
        "-",
        """
            static (int, int) Both(int x) { return (/*@a*/x, 2 * x); }
            static void Main() { var (_, twice) = Both(3); Console.WriteLine(twice); }
        """,
        AtCursor(RemoveUnusedReturnedValueRefactoring.RemoveAsync));

    public static AttackedRefactoring ExtractObjectFromArguments { get; } = ForMembers(
        "ExtractObjectFromArguments",
        "Extract Object from Arguments",
        "extract-object-from-arguments.md",
        "extract-object-from-arguments --at LINE:COLUMN --parameters NAME,NAME --type-name NAME",
        "the parameters, separated by commas, then `:` and the name of the new type",
        "x,y:Point",
        """
            static int /*@a*/Sum(int x, int y) => x + y;
            static void Main() { Console.WriteLine(Sum(1, 2)); }
        """,
        (solution, document, attack, cancellationToken) => ExtractObjectFromArgumentsRefactoring.ExtractAsync(solution, document, attack.Place.Start, attack.Argument.Split(':')[0].Split(','), attack.Argument.Split(':')[^1], null, experimental: true, attack.Has(AllowCallerInfoChanges), cancellationToken));

    public static AttackedRefactoring MakeMethodStatic { get; } = ForMembers(
        "MakeMethodStatic",
        "Make Method Static",
        "make-method-static.md",
        "make-method-static --at LINE:COLUMN",
        NoArgument,
        "-",
        """
            int _x = 3;
            int /*@a*/Twice() => 2 * this._x;
            static void Main() { Console.WriteLine(new P().Twice()); }
        """,
        (solution, document, attack, cancellationToken) => MakeMethodStaticRefactoring.MakeStaticAsync(solution, document, attack.Place.Start, null, experimental: true, attack.Has(AllowCallerInfoChanges), cancellationToken));

    public static AttackedRefactoring ConvertToInstanceMethod { get; } = ForMembers(
        "ConvertToInstanceMethod",
        "Convert Static Method to Instance Method",
        "convert-to-instance-method.md",
        "convert-to-instance-method --at LINE:COLUMN --receiver NAME",
        "the parameter that becomes the receiver",
        "p",
        """
            int _x = 3;
            static int /*@a*/Twice(P p) => 2 * p._x;
            static void Main() { Console.WriteLine(Twice(new P())); }
        """,
        (solution, document, attack, cancellationToken) => ConvertToInstanceMethodRefactoring.MoveAsync(solution, document, attack.Place.Start, attack.Argument, experimental: true, attack.Has(AllowCallerInfoChanges), cancellationToken));

    public static AttackedRefactoring ReorderParameters { get; } = ForMembers(
        "ReorderParameters",
        "Reorder Parameters",
        "reorder-parameters.md",
        "reorder-parameters --at LINE:COLUMN --parameters NAME,NAME",
        "every parameter in the new order, separated by commas",
        "y,x",
        """
            static int /*@a*/Minus(int x, int y) => x - y;
            static void Main() { Console.WriteLine(Minus(1, 2)); }
        """,
        (solution, document, attack, cancellationToken) => ReorderParametersRefactoring.ReorderAsync(solution, document, attack.Place.Start, attack.Argument.Split(','), attack.Has(AllowEvaluationOrderChanges), experimental: true, attack.Has(AllowCallerInfoChanges), cancellationToken),
        AllowEvaluationOrderChanges);

    public static AttackedRefactoring ReplaceDuplicateMethod { get; } = ForMembers(
        "ReplaceDuplicateMethod",
        "Replace Duplicate Method with Call",
        "replace-duplicate-method.md",
        "replace-duplicate-method --at LINE:COLUMN --keep-at LINE:COLUMN",
        "the id of another marker, before the name of the method to keep",
        "kept",
        """
            static int /*@kept*/Twice(int x) => 2 * x;
            static int /*@a*/Double(int x) => 2 * x;
            static void Main() { Console.WriteLine(Twice(1) + Double(2)); }
        """,
        (solution, document, attack, cancellationToken) => ReplaceDuplicateMethodRefactoring.ReplaceAsync(
            solution,
            TestWorkspace.FindDocument(solution, attack.OtherPlaces[attack.Argument].File),
            attack.OtherPlaces[attack.Argument].Start,
            document,
            attack.Place.Start,
            attack.Has(WidenAccessibility),
            experimental: true,
            attack.Has(AllowCallerInfoChanges),
            cancellationToken),
        WidenAccessibility);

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
        ExtractVariable,
        InlineVariable,
        ExtractConstant,
        RemoveDeadAssignment,
        IntroduceGuardClause,
        UnrollLoop,
        IntroduceEmptyConditional,
        ReplaceConditionWithKnownValue,
        SimplifyConstantCondition,
        SplitVariable,
        ReturnFromEachBranch,
        InlineFunction,
        ReplaceParameterWithValue,
        IntroduceParameter,
        RemoveUnusedReturnedValue,
        ExtractObjectFromArguments,
        MakeMethodStatic,
        ConvertToInstanceMethod,
        ReorderParameters,
        ReplaceDuplicateMethod,
    ];

    static Func<Solution, DocumentId, Attack, CancellationToken, Task<RefactoringResult>> AtCursor(
        Func<Solution, DocumentId, int, bool, bool, CancellationToken, Task<RefactoringResult>> refactorAsync)
        => (solution, document, attack, cancellationToken) => refactorAsync(solution, document, attack.Place.Start, true, attack.Has(AllowCallerInfoChanges), cancellationToken);

    static TextSpan SelectionOf(Attack attack) => TextSpan.FromBounds(attack.Place.Start, attack.Place.End);

    static AttackedRefactoring ForStatements(string name, string title, string specPage, string commandLine, string argument, string exampleArgument, string exampleStatements, Func<Solution, DocumentId, Attack, CancellationToken, Task<RefactoringResult>> refactorAsync, params string[] otherOptions)
        => ForMembers(name, title, specPage, commandLine, argument, exampleArgument, "    static void Main()\n    {\n        " + exampleStatements + "\n    }", refactorAsync, otherOptions);

    /// <summary>An experimental refactoring; it attacks a selection if its example does.</summary>
    static AttackedRefactoring ForMembers(string name, string title, string specPage, string commandLine, string argument, string exampleArgument, string exampleMembers, Func<Solution, DocumentId, Attack, CancellationToken, Task<RefactoringResult>> refactorAsync, params string[] otherOptions)
        => new(
            name,
            title,
            specPage,
            commandLine + " --experimental",
            argument,
            AttacksSelections: exampleMembers.Contains("/*[a*/", StringComparison.Ordinal),
            [AllowCallerInfoChanges, .. otherOptions],
            refactorAsync)
        {
            ExampleArgument = exampleArgument,
            ExampleMembers = exampleMembers.ReplaceLineEndings("\n"),
        };
}
