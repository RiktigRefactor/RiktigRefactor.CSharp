using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ChangeComment;
using RiktigRefactor.CSharp.RemoveUnusedReturnedValue;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>Names what each command did, using the code as it was before the change.</summary>
public static class CommitDescriptions
{
    static readonly SymbolDisplayFormat QualifiedName = new(
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
        memberOptions: SymbolDisplayMemberOptions.IncludeContainingType);

    public static async Task<CommitDescription> RenameAsync(Document document, SourceText text, RenameArguments arguments, CancellationToken cancellationToken)
    {
        var symbol = await SymbolAtAsync(document, text, arguments.At, cancellationToken).ConfigureAwait(false);
        var oldName = Qualified(symbol);
        var newName = oldName.EndsWith(symbol.Name, StringComparison.Ordinal) ? oldName[..^symbol.Name.Length] + arguments.NewName : arguments.NewName;
        return new("rename", $"Rename `{oldName}` -> `{newName}`", arguments.At);
    }

    public static async Task<CommitDescription> ExtractIifeAsync(Document document, SourceText text, ExtractIifeArguments arguments, CancellationToken cancellationToken)
        => new("extract-iife", $"Extract IIFE in `{await EnclosingMemberAsync(document, text, arguments.From, cancellationToken).ConfigureAwait(false)}`", Range(arguments.From, arguments.To));

    public static async Task<CommitDescription> ExtractMethodAsync(Document document, SourceText text, ExtractMethodArguments arguments, CancellationToken cancellationToken)
    {
        var model = await SemanticModelOf(document, cancellationToken).ConfigureAwait(false);
        var type = Qualified(EnclosingType(model, Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.From)), cancellationToken));
        var member = await EnclosingMemberAsync(document, text, arguments.From, cancellationToken).ConfigureAwait(false);
        return new("extract-method", $"Extract Method `{type}.{arguments.NewName}` from `{member}`", Range(arguments.From, arguments.To));
    }

    public static async Task<CommitDescription> ExtractVariableAsync(Document document, SourceText text, ExtractVariableArguments arguments, CancellationToken cancellationToken)
        => new("extract-variable", $"Extract Variable `{arguments.NewName}` in `{await EnclosingMemberAsync(document, text, arguments.From, cancellationToken).ConfigureAwait(false)}`", Range(arguments.From, arguments.To));

    public static async Task<CommitDescription> ExtractConstantAsync(Document document, SourceText text, ExtractConstantArguments arguments, CancellationToken cancellationToken)
    {
        var model = await SemanticModelOf(document, cancellationToken).ConfigureAwait(false);
        var types = new[] { arguments.From }.Concat(arguments.Additional.Select(additional => additional.Split('-')[0]))
            .Select(position => EnclosingType(model, Ranges.ToOffset(text, RefactoringCommand.ParsePosition(position)), cancellationToken))
            .ToList();
        var holder = types[0];
        while (!types.All(type => IsInside(type, holder)))
        {
            holder = holder.ContainingType;
        }

        return new("extract-constant", $"Extract Constant `{Qualified(holder)}.{arguments.NewName}`", Range(arguments.From, arguments.To));
    }

    public static async Task<CommitDescription> ExtractObjectAsync(Document document, SourceText text, ExtractObjectArguments arguments, CancellationToken cancellationToken)
    {
        var method = Qualified(await SymbolAtAsync(document, text, arguments.At, cancellationToken).ConfigureAwait(false));
        return new("extract-object-from-arguments", $"Extract Object `{arguments.TypeName}` from Arguments of `{method}`", arguments.At);
    }

    public static async Task<CommitDescription> ReorderParametersAsync(Document document, SourceText text, ReorderParametersArguments arguments, CancellationToken cancellationToken)
    {
        var offset = Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At));
        var function = await ReorderParametersRefactoring.FindFunctionAtAsync(document, offset, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"Found no function at {arguments.At} to name in the commit message.");
        return new("reorder-parameters", $"Reorder Parameters of `{Qualified(function)}`", arguments.At);
    }

    public static async Task<CommitDescription> MakeMethodStaticAsync(Document document, SourceText text, MakeMethodStaticArguments arguments, CancellationToken cancellationToken)
    {
        var method = Qualified(await SymbolAtAsync(document, text, arguments.At, cancellationToken).ConfigureAwait(false));
        return new("make-method-static", $"Make Static `{method}`", arguments.At);
    }

    public static async Task<CommitDescription> ConvertToInstanceMethodAsync(Document document, SourceText text, ConvertToInstanceMethodArguments arguments, CancellationToken cancellationToken)
    {
        var method = (IMethodSymbol)await SymbolAtAsync(document, text, arguments.At, cancellationToken).ConfigureAwait(false);
        var receiverType = method.Parameters.Single(parameter => parameter.Name == arguments.Receiver).Type;
        return new("convert-to-instance-method", $"Make Instance `{Qualified(method)}` on `{Qualified(receiverType)}`", arguments.At);
    }

    public static async Task<CommitDescription> MoveStaticMemberAsync(Document document, SourceText text, MoveStaticMemberArguments arguments, CancellationToken cancellationToken)
    {
        var member = await SymbolAtAsync(document, text, arguments.At, cancellationToken).ConfigureAwait(false);
        return new("move-static-member", $"Move `{Qualified(member)}` -> `{arguments.Target}.{member.Name}`", arguments.At);
    }

    public static async Task<CommitDescription> ReplaceDuplicateMethodAsync(Document document, SourceText text, ReplaceDuplicateMethodArguments arguments, CancellationToken cancellationToken)
    {
        var duplicate = await SymbolAtAsync(document, text, arguments.At, cancellationToken).ConfigureAwait(false);
        var keepDocument = arguments.KeepFile is null ? document : RefactoringCommand.FindDocument(document.Project.Solution, arguments.KeepFile);
        var keepText = await keepDocument.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var kept = await SymbolAtAsync(keepDocument, keepText, arguments.KeepAt, cancellationToken).ConfigureAwait(false);
        return new("replace-duplicate-method", $"Replace Duplicate `{Qualified(duplicate)}` with `{Qualified(kept)}`", arguments.At);
    }

    /// <summary>The commands that take a cursor and nothing else.</summary>
    public static async Task<CommitDescription> ReplaceParameterWithValueAsync(Document document, SourceText text, CursorArguments arguments, CancellationToken cancellationToken)
    {
        var parameter = await SymbolAtAsync(document, text, arguments.At, cancellationToken).ConfigureAwait(false);
        return new("replace-parameter-with-value", $"Replace Parameter `{parameter.Name}` of `{Qualified(parameter.ContainingSymbol)}` with Value", arguments.At);
    }

    public static async Task<CommitDescription> InlineFunctionAsync(Document document, SourceText text, InlineFunctionArguments arguments, CancellationToken cancellationToken)
        => new("inline-function", $"Inline Function `{Qualified(await SymbolAtAsync(document, text, arguments.At, cancellationToken).ConfigureAwait(false))}`", arguments.At);

    public static async Task<CommitDescription> IntroduceParameterAsync(Document document, SourceText text, IntroduceParameterArguments arguments, CancellationToken cancellationToken)
        => new("introduce-parameter", $"Introduce Parameter `{arguments.NewName}` of `{await EnclosingMemberAsync(document, text, arguments.From, cancellationToken).ConfigureAwait(false)}`", Range(arguments.From, arguments.To));

    public static async Task<CommitDescription> RemoveUnusedReturnedValueAsync(Document document, SourceText text, CursorArguments arguments, CancellationToken cancellationToken)
    {
        var model = await SemanticModelOf(document, cancellationToken).ConfigureAwait(false);
        var value = ReturnedValue.Find(model, Ranges.ToOffset(text, RefactoringCommand.ParsePosition(arguments.At)), cancellationToken)!;
        return new("remove-unused-returned-value", $"Remove Unused Returned Value `{value.Name}` of `{Qualified(value.Function)}`", arguments.At);
    }

    public static async Task<CommitDescription> ReplaceConditionWithKnownValueAsync(Document document, SourceText text, ReplaceConditionWithKnownValueArguments arguments, CancellationToken cancellationToken)
        => new("replace-condition-with-known-value", $"Replace Condition with Known Value in `{await EnclosingMemberAsync(document, text, arguments.From, cancellationToken).ConfigureAwait(false)}`", Range(arguments.From, arguments.To));

    public static async Task<CommitDescription> SplitVariableAsync(Document document, SourceText text, SplitVariableArguments arguments, CancellationToken cancellationToken)
    {
        var variable = await SymbolAtAsync(document, text, arguments.At, cancellationToken).ConfigureAwait(false);
        return new("split-variable", $"Split Variable `{arguments.NewName}` from `{Qualified(NamedMemberAround(variable.ContainingSymbol, arguments.At))}.{variable.Name}`", arguments.At);
    }

    /// <summary>Names the declaration right below the comment, or else the innermost one around it, or else the file.</summary>
    /// <param name="words">The refactoring's name, such as <c>Remove Comment</c>.</param>
    public static async Task<CommitDescription> CommentAsync(string name, string words, Document document, SourceText text, CommentArguments arguments, CancellationToken cancellationToken)
    {
        var selection = ExtractConstantCommand.AdditionalSpan(text, Range(arguments.From, arguments.To));
        var declaration = await CommentedDeclaration.FindAsync(document, selection, cancellationToken).ConfigureAwait(false);
        var place = declaration is null ? Path.GetRelativePath(RefactoringCommand.WorkspaceRootOf(arguments.Workspace), document.FilePath!).Replace('\\', '/') : Qualified(declaration);
        return new(name, $"{words} in `{place}`", Range(arguments.From, arguments.To)) { ChangesOnlyComments = true };
    }

    /// <summary>For a command that the specification gives no subject: <c>{words} in `Member`</c>, or in the file when no member holds the cursor.</summary>
    public static Func<Document, SourceText, CursorArguments, CancellationToken, Task<CommitDescription>> InMember(string name, string words)
        => async (document, text, arguments, cancellationToken) =>
        {
            var member = await EnclosingMemberAsync(document, text, arguments.At, cancellationToken).ConfigureAwait(false);
            return new(name, $"{words} in `{member}`", arguments.At);
        };

    /// <summary>For a command whose cursor is on a local variable: <c>{words} `local` in `Member`</c>.</summary>
    public static Func<Document, SourceText, CursorArguments, CancellationToken, Task<CommitDescription>> LocalInMember(string name, string words)
        => async (document, text, arguments, cancellationToken) =>
        {
            var local = await SymbolAtAsync(document, text, arguments.At, cancellationToken).ConfigureAwait(false);
            return new(name, $"{words} `{local.Name}` in `{Qualified(NamedMemberAround(local.ContainingSymbol, arguments.At))}`", arguments.At);
        };

    static async Task<ISymbol> SymbolAtAsync(Document document, SourceText text, string at, CancellationToken cancellationToken)
    {
        var offset = Ranges.ToOffset(text, RefactoringCommand.ParsePosition(at));
        var symbol = await SymbolFinder.FindSymbolAtPositionAsync(document, offset, cancellationToken).ConfigureAwait(false);
        return symbol?.OriginalDefinition ?? throw new InvalidOperationException($"Found no symbol at {at} to name in the commit message.");
    }

    static async Task<string> EnclosingMemberAsync(Document document, SourceText text, string at, CancellationToken cancellationToken)
    {
        var model = await SemanticModelOf(document, cancellationToken).ConfigureAwait(false);
        return Qualified(NamedMemberAround(model.GetEnclosingSymbol(Ranges.ToOffset(text, RefactoringCommand.ParsePosition(at)), cancellationToken), at));
    }

    static ISymbol NamedMemberAround(ISymbol? member, string at)
    {
        while (member is ILocalSymbol or IMethodSymbol { MethodKind: MethodKind.AnonymousFunction or MethodKind.LocalFunction })
        {
            member = member.ContainingSymbol;
        }

        return member ?? throw new InvalidOperationException($"Found no member at {at} to name in the commit message.");
    }

    static async Task<SemanticModel> SemanticModelOf(Document document, CancellationToken cancellationToken)
        => await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false) ?? throw new InvalidOperationException($"`{document.Name}` has no semantic model.");

    static INamedTypeSymbol EnclosingType(SemanticModel model, int offset, CancellationToken cancellationToken)
    {
        var symbol = model.GetEnclosingSymbol(offset, cancellationToken);
        while (symbol is not INamedTypeSymbol)
        {
            symbol = symbol?.ContainingSymbol ?? throw new InvalidOperationException("Found no type to name in the commit message.");
        }

        return (INamedTypeSymbol)symbol;
    }

    static bool IsInside(INamedTypeSymbol type, INamedTypeSymbol holder)
    {
        for (var candidate = type; candidate is not null; candidate = candidate.ContainingType)
        {
            if (SymbolEqualityComparer.Default.Equals(candidate, holder))
            {
                return true;
            }
        }

        return false;
    }

    static string Qualified(ISymbol symbol) => symbol.ToDisplayString(QualifiedName);

    static string Range(string from, string to) => $"{from}-{to}";
}
