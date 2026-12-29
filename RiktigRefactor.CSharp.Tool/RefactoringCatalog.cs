using RiktigRefactor.CSharp.ChainExclusiveIfs;
using RiktigRefactor.CSharp.ConsolidateConditionalFragments;
using RiktigRefactor.CSharp.InlineVariable;
using RiktigRefactor.CSharp.IntroduceGuardClause;
using RiktigRefactor.CSharp.JoinNestedIfs;
using RiktigRefactor.CSharp.MoveStatementIntoBranches;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.RemoveDeadAssignment;
using RiktigRefactor.CSharp.RemoveUnusedReturnedValue;
using RiktigRefactor.CSharp.RemoveUnusedUsing;
using RiktigRefactor.CSharp.ReplaceParameterWithValue;
using RiktigRefactor.CSharp.ReturnFromEachBranch;
using RiktigRefactor.CSharp.SimplifyConstantCondition;
using RiktigRefactor.CSharp.SplitAndCondition;
using RiktigRefactor.CSharp.UnrollLoop;
using Refactor = System.Func<Microsoft.CodeAnalysis.Solution, Microsoft.CodeAnalysis.DocumentId, int, bool, bool, System.Threading.CancellationToken, System.Threading.Tasks.Task<RiktigRefactor.CSharp.Protocol.RefactoringResult>>;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Every refactoring of the tool, in the order in which they are listed.</summary>
public static class RefactoringCatalog
{
    public const string AllOccurrences = "allOccurrences";

    static readonly RefactoringOption NewName = new("newName", OptionKind.Text, "The new identifier.", IsRequired: true);

    public const string NewLocalNames = "newLocalNames";

    public static IReadOnlyList<RefactoringDefinition> All { get; } =
    [
        new(
            "rename",
            LocationKind.Cursor,
            "Rename a symbol and every reference to it.",
            "a name is wrong, vague or abbreviated, or no longer fits. A search and replace would also change other things.",
            "A cursor on the identifier in a declaration or a use of the symbol.",
            "Every declaration and use is in the workspace, the new name collides with nothing, and no code finds the symbol by the spelling of its name or may use that spelling as data.",
            [RefusalCodes.ConflictingDeclaration, RefusalCodes.NotRenameable, RefusalCodes.DynamicAccessPossible, RefusalCodes.NameMayBeData, RefusalCodes.BindingWouldChange],
            [
                NewName,
                new("allowDynamicAccess", OptionKind.Boolean, "Rename even if a dynamic operation or reflection uses the old or new name, with a warning at each such use. The program's behavior can change there."),
                new("allowDynamicBindingAccess", OptionKind.Boolean, "The part of `allowDynamicAccess` for operations on a `dynamic` value, or with one as an argument."),
                new("allowReflectionAccess", OptionKind.Boolean, "The part of `allowDynamicAccess` for calls of the reflection API that are given the name, such as `GetMethod(\"Total\")`, and for strings with the full name of a type."),
                new("allowNameTextChanges", OptionKind.Boolean, "Rename even if a string that `nameof`, `[CallerMemberName]` or `[CallerArgumentExpression]` makes of a name changes and may be data, such as a JSON key or a column name, with a warning at each such use. The program's behavior can change there."),
            ],
            request => RenameCommand.Runnable(new RenameArguments(request.Workspace, request.File, request.At, request.Text("newName"), false, false, request.Flag("allowDynamicAccess"), request.Flag("allowNameTextChanges"), AllowDynamicBindingAccess: request.Flag("allowDynamicBindingAccess"), AllowReflectionAccess: request.Flag("allowReflectionAccess"))))
        {
            IsProven = true,
        },
        new(
            "extract-iife",
            LocationKind.Range,
            "Extract Non-capturing Lambda / IIFE: wrap the selected expression or statements in an immediately-invoked static lambda.",
            "you want to see what a block of a long method reads and writes before deciding where it belongs. Use extract_method if you have a name for it.",
            "A range: one expression, or whole statements of one block.",
            "No jump out of the selection, and every variable it uses can be passed in and returned.",
            [RefusalCodes.InvalidSelection, RefusalCodes.NonLocalControlFlow, RefusalCodes.CapturedVariable],
            [],
            request => ExtractIifeCommand.Runnable(new ExtractIifeArguments(request.Workspace, request.File, request.At, request.To, false, false, request.Flag(RefactoringDefinition.AllowCallerInfoChanges))))
        {
            IsProven = true,
        },
        new(
            "extract-method",
            LocationKind.Range,
            "Move the selected expression or statements into a new private method declared after the enclosing member, and call it in their place.",
            "a part of a method does one thing that you can name, or you want to test or reuse it.",
            "A range: one expression, or whole statements of one block, inside a method, constructor, accessor, operator or local function.",
            "No jump out of the selection, the new name is written nowhere in the containing type, and the types can be written out.",
            [RefusalCodes.InvalidSelection, RefusalCodes.NameCollision, RefusalCodes.CapturedVariable],
            [NewName],
            request => ExtractMethodCommand.Runnable(new ExtractMethodArguments(request.Workspace, request.File, request.At, request.To, request.Text("newName"), false, false, request.Flag(RefactoringDefinition.AllowCallerInfoChanges))))
        {
            IsProven = true,
        },
        new(
            "make-method-static",
            LocationKind.Cursor,
            "Turn the instance method at the cursor into a static method that takes the receiver as its first parameter.",
            "a method uses little of its object, is hard to test, or is to move to another type.",
            "A cursor on the method's name.",
            "The method is not virtual, an override or an interface implementation, and every use is a plain call on a proven non-null receiver.",
            [RefusalCodes.DynamicDispatch, RefusalCodes.ReceiverMayBeNull, RefusalCodes.MethodGroupReference],
            [new("receiverName", OptionKind.Text, "The name of the new receiver parameter. Defaults to the type's name in camel case.")],
            request => MakeMethodStaticCommand.Runnable(new MakeMethodStaticArguments(request.Workspace, request.File, request.At, request.TextOrNull("receiverName"), false, false, request.Flag(RefactoringDefinition.AllowCallerInfoChanges)))),
        new(
            "move-static-member",
            LocationKind.Cursor,
            "Move the static member at the cursor to another type, and update every reference.",
            "a static member is used more by another type than by its own.",
            "A cursor on the member's name.",
            "The target is in the same project, static initialization runs at the same time, and every reference is written through a type name.",
            [RefusalCodes.NotMovable, RefusalCodes.InitializationOrder, RefusalCodes.Inaccessible],
            [
                new("target", OptionKind.Text, "The namespace-qualified name of the type to move the member to, such as Shop.Pricing.", IsRequired: true, NamesWhatExists: true),
                new("widenAccessibility", OptionKind.Boolean, "Widen the moved member, and members of its type that it uses, as far as the move requires."),
                new("createTarget", OptionKind.Boolean, "Create the target as a static class in a new file next to the member's file, if no type has its name."),
            ],
            request => MoveStaticMemberCommand.Runnable(new MoveStaticMemberArguments(request.Workspace, request.File, request.At, request.Text("target"), false, false, request.Flag("widenAccessibility"), request.Flag("createTarget"), request.Flag(RefactoringDefinition.AllowCallerInfoChanges))))
        {
            IsProven = true,
        },
        new(
            "convert-to-instance-method",
            LocationKind.Cursor,
            "Turn the static method at the cursor into an instance method on the type of one of its parameters.",
            "a static method works mostly on one of its parameters, whose class is yours to change.",
            "A cursor on the method's name.",
            "The receiver is a required by-value parameter of a class in the same project, and every call passes a proven non-null argument that can be evaluated first.",
            [RefusalCodes.InvalidReceiver, RefusalCodes.ReceiverMayBeNull, RefusalCodes.EvaluationOrder],
            [new("receiver", OptionKind.Text, "The name of the parameter that becomes the receiver.", IsRequired: true, NamesWhatExists: true)],
            request => ConvertToInstanceMethodCommand.Runnable(new ConvertToInstanceMethodArguments(request.Workspace, request.File, request.At, request.Text("receiver"), false, false, request.Flag(RefactoringDefinition.AllowCallerInfoChanges)))),
        new(
            "replace-duplicate-method",
            LocationKind.Cursor,
            "Retarget every reference to the duplicate method at the cursor (location) to an identical method (keep), and delete the duplicate.",
            "two whole methods do the same thing.",
            "A cursor on the duplicate's name, in its declaration or a reference; options.keep is a cursor on the method to keep.",
            "The two methods are identical after binding, and no code can tell them apart.",
            [RefusalCodes.NotEquivalent, RefusalCodes.NotReplaceable, RefusalCodes.MethodIdentityObservable],
            [
                new("keep", OptionKind.Location, "The method to keep: a cursor on its name.", IsRequired: true),
                new("widenAccessibility", OptionKind.Boolean, "Widen the kept method as far as the references retargeted to it require."),
            ],
            PrepareReplaceDuplicateMethod),
        new(
            "extract-variable",
            LocationKind.Range,
            "Assign the selected expression to a new local declared before its statement, and use the local in its place.",
            "an expression takes thought to read, or deserves a name.",
            "A range: one value expression; options.additionalOccurrences are further occurrences of it, in its statement or later ones of the block.",
            "The expression is evaluated exactly once, can be evaluated first, and keeps its type in a var local. With other occurrences: nothing between them may change its value.",
            [RefusalCodes.InvalidSelection, RefusalCodes.EvaluationOrder, RefusalCodes.TargetTypedExpression, RefusalCodes.VariableMayChange, RefusalCodes.OccurrenceNotSupported],
            [
                NewName,
                new(AllOccurrences, OptionKind.Boolean, "Replace every occurrence of the expression in the function, or refuse with each place that prevents it."),
                new("additionalOccurrences", OptionKind.LocationList, "Further occurrences of the same expression in the same file, each a range."),
                new("allowFewerEvaluations", OptionKind.Boolean, "Evaluate the expression once, with a warning, even if it can run code, or if something may change an object that it reads before an additional occurrence. The program's behavior can change there."),
            ],
            request => ExtractVariableCommand.Runnable(new ExtractVariableArguments(
                request.Workspace,
                request.File,
                request.At,
                request.To,
                request.Text("newName"),
                false,
                false,
                request.Flag(RefactoringDefinition.AllowCallerInfoChanges),
                Additional: [.. request.Further("additionalOccurrences").Select(occurrence => $"{occurrence.At}-{occurrence.To}")],
                All: request.Flag(AllOccurrences),
                AllowFewerEvaluations: request.Flag("allowFewerEvaluations")))),
        new(
            "extract-constant",
            LocationKind.Range,
            "Move the selected literal to a new private const field, or static readonly for a collection, of the innermost type that holds every occurrence, and use the constant in its place.",
            "a literal has a meaning that its value does not tell.",
            "A range: one number, string, character or boolean literal, or an array, Dictionary or HashSet of constants that is only read there; options.additionalOccurrences are further equal literals in the same file.",
            "The literal is not part of a larger constant expression, and the new name is free.",
            [RefusalCodes.InvalidSelection, RefusalCodes.LiteralInConstantExpression, RefusalCodes.MutableLiteralMayEscape, RefusalCodes.OccurrenceDiffers],
            [NewName, new("additionalOccurrences", OptionKind.LocationList, "Further occurrences of the same literal in the same file, each a range.")],
            request => ExtractConstantCommand.Runnable(new ExtractConstantArguments(request.Workspace, request.File, request.At, request.To, request.Text("newName"), [.. request.Further("additionalOccurrences").Select(occurrence => $"{occurrence.At}-{occurrence.To}")], false, false, request.Flag(RefactoringDefinition.AllowCallerInfoChanges)))),
        Cursor(
            "return-from-each-branch",
            "Return the value from each branch of the if chain that assigns the variable returned right after it.",
            "each branch only sets a variable that is returned right after.",
            "A cursor on the variable's name in the return statement or in a branch's assignment.",
            "Every branch, with a final else, ends with a plain assignment of the variable, and nothing else can see the variable.",
            [RefusalCodes.BranchesDoNotAssign, RefusalCodes.NotLocalVariable, RefusalCodes.ReturnConversionDiffers],
            ReturnFromEachBranchRefactoring.ReturnAsync,
            CommitDescriptions.InMember("return-from-each-branch", "Return from Each Branch")),
        Cursor(
            "unroll-loop",
            "Replace the for or foreach loop at the cursor, which runs a small known number of times, with one copy of its body per iteration.",
            "a loop over a few fixed values treats some of them differently.",
            "A cursor on the for or foreach keyword.",
            "The loop runs 1 to 10 times over literals, and its body does not jump out of it or assign its variable.",
            [RefusalCodes.UnsupportedLoop, RefusalCodes.IterationCount, RefusalCodes.NonLocalControlFlow],
            UnrollLoopRefactoring.UnrollAsync,
            CommitDescriptions.InMember("unroll-loop", "Unroll Loop")),
        Cursor(
            "replace-parameter-with-value",
            "Move the literal that every call passes for the parameter at the cursor into the method as a local, and drop the parameter and the arguments.",
            "a parameter offers a choice that nobody makes.",
            "A cursor on the parameter's name.",
            "Every use of the method is a call that passes the same literal.",
            [RefusalCodes.ArgumentsDiffer, RefusalCodes.ArgumentNotLiteral, RefusalCodes.DynamicDispatch],
            ReplaceParameterWithValueRefactoring.ReplaceAsync,
            CommitDescriptions.ReplaceParameterWithValueAsync),
        new(
            "introduce-parameter",
            LocationKind.Range,
            "Turn the selected expression of a method into a parameter, and pass the expression at every call.",
            "a method decides something that its callers or a test should choose, such as a rate or the current time.",
            "A range: one expression in the body of a method or a local function.",
            "Every call is known, and the expression is a constant, or the method evaluates it once and before everything else.",
            [RefusalCodes.EvaluationOrder, RefusalCodes.UsesLocalDeclaration, RefusalCodes.ArgumentNotRepeatable, RefusalCodes.DynamicDispatch],
            [NewName, new("useDefaultValue", OptionKind.Boolean, "Make the selected literal the default value of the parameter, and leave every call as it is.")],
            request => IntroduceParameterCommand.Runnable(new IntroduceParameterArguments(request.Workspace, request.File, request.At, request.To, request.Text("newName"), request.Flag("useDefaultValue"), request.Flag(RefactoringDefinition.AllowCallerInfoChanges)))),
        Cursor(
            "remove-unused-returned-value",
            "Take the value at the cursor, which no caller reads, out of the tuple that a method returns, and out of every caller.",
            "a method returns several values, and nobody reads one of them.",
            "A cursor on the value in `return (a, b);`, or on the variable that receives it in `var (a, b) = F();`.",
            "Every use of the method is a call that takes the tuple apart, and no caller reads the value, which is a number, a string or another plain one.",
            [RefusalCodes.VariableIsRead, RefusalCodes.ValueHasEffect, RefusalCodes.ValueEndMayMatter],
            RemoveUnusedReturnedValueRefactoring.RemoveAsync,
            CommitDescriptions.RemoveUnusedReturnedValueAsync),
        Cursor(
            "inline-variable",
            "Replace every use of the local variable at the cursor, which is assigned once, with its value, and delete the declaration.",
            "a variable says no more than the expression it holds.",
            "A cursor on the variable's name.",
            "The variable is assigned only where it is declared, and its value is stable or has one use in the next statement.",
            [RefusalCodes.NotAssignedOnce, RefusalCodes.ValueNotStable, RefusalCodes.UnsupportedLayout],
            InlineVariableRefactoring.InlineAsync,
            CommitDescriptions.LocalInMember("inline-variable", "Inline Variable")),
        Cursor(
            "remove-dead-assignment",
            "Delete the assignment to the local variable at the cursor, which is never read, when evaluating its value does nothing.",
            "a value is computed into a variable and never used.",
            "A cursor on the variable's name in the assignment or declaration.",
            "The variable is never read, and evaluating the value can neither do anything nor fail.",
            [RefusalCodes.VariableIsRead, RefusalCodes.ValueHasEffect, RefusalCodes.UnsupportedLayout],
            RemoveDeadAssignmentRefactoring.RemoveAsync,
            CommitDescriptions.LocalInMember("remove-dead-assignment", "Remove Dead Assignment")),
        new(
            "change-comment",
            LocationKind.Range,
            "Replace the selected comment with another one, and prove that the program stays the same.",
            "a comment is wrong, stale or badly put. The caller decides so, and gives the new text; the tool can't tell whether it is true.",
            "A range: exactly one whole comment, which is a block comment, or all the line comments on consecutive lines that start in the same column.",
            "The compiler reads the same code before and after, and neither comment is one that it reads itself, such as <auto-generated>.",
            [RefusalCodes.NotOneWholeComment, RefusalCodes.NewTextNotOneComment, RefusalCodes.CommentReadByLanguage],
            [new("newText", OptionKind.LongText, "The new comment with its delimiters, such as `// Sorted by date.`, on one line or several.", IsRequired: true)],
            request => CommentCommand.Runnable(new CommentArguments(request.Workspace, request.File, request.At, request.To, request.Text("newText"), request.Flag(RefactoringDefinition.AllowCallerInfoChanges)))),
        new(
            "remove-comment",
            LocationKind.Range,
            "Delete the selected comment, and prove that the program stays the same.",
            "a comment says only what the code says, or is no longer true.",
            "A range: exactly one whole comment, as for change_comment, which is the one to use to drop only some lines.",
            "The compiler reads the same code before and after, and the comment is none that it reads itself, such as <auto-generated>.",
            [RefusalCodes.NotOneWholeComment, RefusalCodes.CommentReadByLanguage],
            [],
            request => CommentCommand.Runnable(new CommentArguments(request.Workspace, request.File, request.At, request.To, null, request.Flag(RefactoringDefinition.AllowCallerInfoChanges)))),
        Cursor(
            "remove-unused-using",
            "Delete the using directive at the cursor, when the compiler reports it as unnecessary and no name would bind differently.",
            "a using directive is left over.",
            "A cursor on the using keyword or a name of the directive.",
            "The compiler reports the directive as unnecessary, and the file has no preprocessor directives.",
            [RefusalCodes.NameIsUsed, RefusalCodes.PreprocessorRegion, RefusalCodes.UnsupportedLayout],
            RemoveUnusedUsingRefactoring.RemoveAsync,
            CommitDescriptions.InMember("remove-unused-using", "Remove Unused Using")),
        Cursor(
            "introduce-guard-clause",
            "Make the if at the cursor leave early, and un-nest its body or its else: an if that ends a void method or a loop body, that comes right before a jump such as return, or that has a branch which leaves.",
            "the main path of a method is indented inside a condition.",
            "A cursor on the if keyword.",
            "The if has no else and is the last statement of a void method or a loop body, or comes right before return, throw, break or continue; or one of its branches never reaches its end.",
            [RefusalCodes.NoGuardForm, RefusalCodes.UnsupportedLayout],
            IntroduceGuardClauseRefactoring.IntroduceAsync,
            CommitDescriptions.InMember("introduce-guard-clause", "Introduce Guard Clause")),
        Cursor(
            "split-and-condition",
            "Split the if at the cursor at the first && of its condition, into an if with another if in it.",
            "you want to treat one part of a condition on its own.",
            "A cursor on the if keyword.",
            "The if has no else, its body has braces, and the operands are plain bool.",
            [RefusalCodes.UnsupportedIf, RefusalCodes.UnsupportedCondition, RefusalCodes.VariableScope],
            SplitAndConditionRefactoring.SplitAsync,
            CommitDescriptions.InMember("split-and-condition", "Split And-Condition")),
        Cursor(
            "join-nested-ifs",
            "Join the if at the cursor, whose body is only another if, with that if, into one if with both conditions.",
            "two nested ifs make one condition.",
            "A cursor on the outer if keyword.",
            "Neither if has an else, the inner if is all of the outer body, and the conditions are plain bool.",
            [RefusalCodes.UnsupportedIf, RefusalCodes.UnsupportedCondition, RefusalCodes.VariableScope],
            JoinNestedIfsRefactoring.JoinAsync,
            CommitDescriptions.InMember("join-nested-ifs", "Join Nested Ifs")),
        Cursor(
            "chain-exclusive-ifs",
            "Make the if after the one at the cursor an else if of it, when both compare the same variable with different constants.",
            "consecutive ifs can never both run.",
            "A cursor on the first if keyword.",
            "Both conditions compare the same unchanging variable with different constants.",
            [RefusalCodes.NotExclusive, RefusalCodes.VariableMayChange, RefusalCodes.UnsupportedCondition],
            ChainExclusiveIfsRefactoring.ChainAsync,
            CommitDescriptions.InMember("chain-exclusive-ifs", "Chain Exclusive Ifs")),
        Cursor(
            "consolidate-duplicate-conditional-fragments",
            "Move the statement that ends every branch of the if chain at the cursor out of the branches, to right after the chain.",
            "every branch ends with the same statement.",
            "A cursor on the first if keyword of the chain.",
            "Every branch, with a final else, has braces and ends with the same statement meaning the same.",
            [RefusalCodes.BranchesEndDifferently, RefusalCodes.UnsupportedIf, RefusalCodes.UnsupportedLayout],
            ConsolidateConditionalFragmentsRefactoring.ConsolidateAsync,
            CommitDescriptions.InMember("consolidate-duplicate-conditional-fragments", "Consolidate Duplicate Conditional Fragments")),
        Cursor(
            "move-statement-into-branches",
            "Move the statement at the cursor, which comes right after an if chain, to the end of each branch that can reach it.",
            "a statement belongs to the cases that an if chain tells apart, such as before specializing them.",
            "A cursor on the start of the statement that follows the if chain.",
            "The chain's branches have braces, and every copy of the statement means the same.",
            [RefusalCodes.UnsupportedIf, RefusalCodes.UnsupportedLayout, RefusalCodes.DeclarationEscapes],
            MoveStatementIntoBranchesRefactoring.MoveAsync,
            CommitDescriptions.InMember("move-statement-into-branches", "Move Statement into Branches")),
        new(
            "split-variable",
            LocationKind.Cursor,
            "Give the assignment at the cursor, and the reads that only it reaches, a new variable.",
            "a local variable is assigned more than once and means something else each time, such as after unrolling a loop.",
            "A cursor on the variable in an assignment statement, not in its declaration.",
            "The variable is a plain local or parameter that no lambda uses, and no read gets both the assignment's value and another one.",
            [RefusalCodes.ValueMayReachOtherUses, RefusalCodes.VariableMayChange, RefusalCodes.CapturedVariable],
            [NewName],
            request => SplitVariableCommand.Runnable(new SplitVariableArguments(request.Workspace, request.File, request.At, request.Text("newName")))),
        new(
            "introduce-empty-conditional",
            LocationKind.Cursor,
            "Put an if with an else, both empty, before the statement at the cursor.",
            "nested code tests one condition again and again: move the code into both branches (`move-statement-into-branches`), and simplify each.",
            "A cursor on the statement.",
            "The condition tests only local variables and parameters: a bool, a comparison with a constant, or a test for null.",
            [RefusalCodes.UnsupportedCondition, RefusalCodes.UnsupportedLayout],
            [new("condition", OptionKind.Text, "The condition of the new `if`, such as `kind is null`.", IsRequired: true)],
            request => IntroduceEmptyConditionalCommand.Runnable(new IntroduceEmptyConditionalArguments(request.Workspace, request.File, request.At, request.Text("condition")))),
        new(
            "replace-condition-with-known-value",
            LocationKind.Range,
            "Replace the selected condition, which an if around it has already decided, with true or false.",
            "a branch tests again what its `if` has tested; `simplify-constant-condition` then removes the code that never runs.",
            "A range: one condition in a branch of an if, or a larger one that contains it.",
            "The condition tests local variables and parameters, and nothing in the outer if assigns them.",
            [RefusalCodes.ConditionNotKnown, RefusalCodes.VariableMayChange, RefusalCodes.NotLocalVariable],
            [],
            request => ReplaceConditionWithKnownValueCommand.Runnable(new ReplaceConditionWithKnownValueArguments(request.Workspace, request.File, request.At, request.To, request.Flag(RefactoringDefinition.AllowCallerInfoChanges)))),
        Cursor(
            "simplify-constant-condition",
            "Replace the if at the cursor, or the else if, whose condition literals alone decide, with the branch that runs.",
            "unrolling a loop or inlining a variable left a condition such as 1 == 2.",
            "A cursor on the if keyword, also that of an else if.",
            "The condition has only literals, comparisons, !, && and ||, and the branch that never runs does nothing by being there.",
            [RefusalCodes.UnsupportedCondition, RefusalCodes.UnsupportedConstruct, RefusalCodes.PreprocessorRegion],
            SimplifyConstantConditionRefactoring.SimplifyAsync,
            CommitDescriptions.InMember("simplify-constant-condition", "Simplify Constant Condition")),
        new(
            "inline-function",
            LocationKind.Cursor,
            "Replace the call of a static method at the cursor with the method's body, assigning the arguments to new locals first.",
            "a method says no more than its body, or one call needs its own version of the code.",
            "A cursor on the method's name in the call, or with `inlineAll` also in its declaration.",
            "The method is a static method whose only `return` is its last statement, its body means the same at the call, and the names of its variables are free there.",
            [RefusalCodes.UnsupportedBody, RefusalCodes.NotStaticMethod, RefusalCodes.NameCollision, RefusalCodes.Inaccessible],
            [
                new("inlineAll", OptionKind.Boolean, "Inline every call of the method, and delete the method."),
                new(NewLocalNames, OptionKind.Names, "The name in the caller of a parameter or local of the method, for when the caller already uses its own.", NamesWhatExists: true),
            ],
            request => InlineFunctionCommand.Runnable(new InlineFunctionArguments(request.At, request.Flag("inlineAll"), request.Names(NewLocalNames), request.Flag(RefactoringDefinition.AllowCallerInfoChanges)))),
        new(
            "extract-object-from-arguments",
            LocationKind.Cursor,
            "Group contiguous parameters of the method at the cursor into a new record, passed as one argument built at every call.",
            "some parameters belong together and are passed around together.",
            "A cursor on the method's name.",
            "The parameters are adjacent, the body does not assign them, and every call can be rewritten.",
            [RefusalCodes.NonContiguousParameters, RefusalCodes.ParameterAssigned, RefusalCodes.DynamicDispatch],
            [
                new("parameters", OptionKind.TextList, "The names of the contiguous parameters to group into the new record, in order.", IsRequired: true, NamesWhatExists: true),
                new("typeName", OptionKind.Text, "The name of the new record type.", IsRequired: true),
                new("parameterName", OptionKind.Text, "The name of the new parameter. Defaults to the type name in camelCase."),
            ],
            request => ExtractObjectCommand.Runnable(new ExtractObjectArguments(request.Workspace, request.File, request.At, request.List("parameters"), request.Text("typeName"), request.TextOrNull("parameterName"), false, false, request.Flag(RefactoringDefinition.AllowCallerInfoChanges)))),
        new(
            "reorder-parameters",
            LocationKind.Cursor,
            "Change the order of the parameters of the function at the cursor, and update every call so that each argument reaches the same parameter.",
            "parameters are in an order that reads badly, or must be adjacent for extract_object_from_arguments.",
            "A cursor on the function's name, in its declaration or a call.",
            "The function is a method, constructor or local function that is not virtual or an override, and the arguments can be evaluated in the same order.",
            [RefusalCodes.EvaluationOrder, RefusalCodes.DynamicDispatch, RefusalCodes.InvalidOrder],
            [
                new("parameters", OptionKind.TextList, "The names of all the parameters, in the new order. The receiver of an extension method is not listed.", IsRequired: true, NamesWhatExists: true),
                new("allowEvaluationOrderChanges", OptionKind.Boolean, "Evaluate the arguments of a call in another order, with a warning at the call, where the order may matter and naming the arguments can't keep it."),
            ],
            request => ReorderParametersCommand.Runnable(new ReorderParametersArguments(request.Workspace, request.File, request.At, request.List("parameters"), false, false, request.Flag("allowEvaluationOrderChanges"), request.Flag(RefactoringDefinition.AllowCallerInfoChanges)))),
    ];

    public static RefactoringDefinition? Find(string name) => All.FirstOrDefault(definition => definition.Name == name);

    /// <summary>A refactoring that takes a cursor and nothing else.</summary>
    static RefactoringDefinition Cursor(
        string name,
        string summary,
        string useWhen,
        string locationMustCover,
        string preconditions,
        IReadOnlyList<string> commonRefusals,
        Refactor refactor,
        Func<Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.Text.SourceText, CursorArguments, CancellationToken, Task<CommitDescription>> describe)
        => new(
            name,
            LocationKind.Cursor,
            summary,
            useWhen,
            locationMustCover,
            preconditions,
            commonRefusals,
            [],
            request => CursorCommand.Runnable(new CursorArguments(request.Workspace, request.File, request.At, false, false, request.Flag(RefactoringDefinition.AllowCallerInfoChanges)), refactor, describe));

    static RunnableRefactoring PrepareReplaceDuplicateMethod(ResolvedRequest request)
    {
        var keep = request.Further("keep")[0];
        var isSameFile = keep.File == request.File;
        return ReplaceDuplicateMethodCommand.Runnable(new ReplaceDuplicateMethodArguments(
            request.Workspace,
            request.File,
            request.At,
            isSameFile ? null : keep.File,
            keep.At,
            false,
            false,
            request.Flag("widenAccessibility"),
            request.Flag(RefactoringDefinition.AllowCallerInfoChanges)));
    }
}
