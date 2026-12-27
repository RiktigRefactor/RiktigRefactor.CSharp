using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.RemoveUnusedReturnedValue;

/// <summary>What a call of the function does with the values: it takes them apart, or uses none.</summary>
/// <param name="Assignment">What takes them apart, or null when the call is a statement by itself.</param>
public record ReceivedValues(FunctionCall Call, AssignmentExpressionSyntax? Assignment)
{
    /// <summary>What receives each value, in <c>(a, var b)</c> or <c>var (a, b)</c>.</summary>
    public static IReadOnlyList<SyntaxNode> TargetsOf(ExpressionSyntax left) => left switch
    {
        TupleExpressionSyntax tuple => [.. tuple.Arguments.Select(argument => argument.Expression)],
        DeclarationExpressionSyntax { Designation: ParenthesizedVariableDesignationSyntax several } => several.Variables,
        _ => [],
    };

    /// <returns>Null where the call uses the tuple as a whole, or in another way.</returns>
    public static ReceivedValues? Of(FunctionCall call) => call.Node.Parent switch
    {
        ExpressionStatementSyntax => new ReceivedValues(call, null),
        AssignmentExpressionSyntax { Parent: ExpressionStatementSyntax, RawKind: (int)SyntaxKind.SimpleAssignmentExpression } assignment when assignment.Right == call.Node && TargetsOf(assignment.Left).Count > 0 => new ReceivedValues(call, assignment),
        _ => null,
    };

    static RefusalReason Refuse(SyntaxNode node, string code, string message, string? suggestion = null)
        => new(code, message, Ranges.FromSpan(node.SyntaxTree, node.Span), suggestion);

    /// <summary>Finds a use of the value, or what else prevents that this call receives one value less.</summary>
    public RefusalReason? FindProblem(int index, CancellationToken cancellationToken)
    {
        if (Assignment is null)
        {
            return null;
        }

        var targets = TargetsOf(Assignment.Left);
        if (Assignment.ContainsDirectives)
        {
            return Refuse(Assignment, RefusalCodes.PreprocessorRegion, "A directive is in the code that receives the values.");
        }

        if (targets.Count == 2 && !CanReceiveAlone(targets[1 - index], cancellationToken))
        {
            return Refuse(targets[1 - index], RefusalCodes.UnsupportedConstruct, "The other value goes to something other than a variable or a field of the same object, which is evaluated in another order in an assignment without a tuple.");
        }

        return IsDiscarded(targets[index], cancellationToken) ? null
            : VariableIn(targets[index], cancellationToken) is not { } variable ? Refuse(targets[index], RefusalCodes.VariableIsRead, "The value goes to something other than a local variable, which other code may read.")
            : FindUse(variable, targets[index], cancellationToken) is { } use ? Refuse(use, RefusalCodes.VariableIsRead, $"`{variable.Name}`, which receives the value, is used here.")
            : ReleasedValues.IsPlainValue(variable.Type) ? null
            : Refuse(targets[index], RefusalCodes.ValueEndMayMatter, $"`{variable.Name}` may hold another object, which the assignment lets go of.");
    }

    /// <summary>Takes the target of the value away; the only one that is left stands without parentheses.</summary>
    public IReadOnlyList<SourceEdit> Edits(int index, CancellationToken cancellationToken)
    {
        if (Assignment is null)
        {
            return [];
        }

        var (document, left) = (Call.Document, Assignment.Left);
        var separated = left is TupleExpressionSyntax tuple ? tuple.Arguments.GetWithSeparators() : ((ParenthesizedVariableDesignationSyntax)((DeclarationExpressionSyntax)left).Designation).Variables.GetWithSeparators();
        var targets = TargetsOf(left);
        if (targets.Count > 2)
        {
            var removal = SourceEdit.Delete(document, ListItems.RemovalSpan(separated, index));
            return left is DeclarationExpressionSyntax several
                ? [SourceEdit.Replace(document, several.Type.Span, new TypePiece(several.Type.ToString(), Without((INamedTypeSymbol)Call.Model.GetTypeInfo(several.Type, cancellationToken).Type!, index))), removal]
                : [removal];
        }

        var kept = targets[1 - index];
        if (IsDiscarded(kept, cancellationToken))
        {
            return [SourceEdit.Replace(document, left.Span, new NamePiece("_", new BindsToDiscard()))];
        }

        SourcePiece[] type = left is DeclarationExpressionSyntax && kept is SingleVariableDesignationSyntax variable
            ? [new TypePiece("var", TypeOfVar(((ILocalSymbol)Call.Model.GetDeclaredSymbol(variable, cancellationToken)!).Type, left)), new LiteralPiece(" ")]
            : [];
        return
        [
            SourceEdit.Replace(document, TextSpan.FromBounds(left.SpanStart, kept.SpanStart), type),
            SourceEdit.Delete(document, TextSpan.FromBounds(kept.Span.End, left.Span.End)),
        ];
    }

    INamedTypeSymbol Without(INamedTypeSymbol tuple, int index)
    {
        var left = tuple.TupleElements.Where((_, place) => place != index).ToList();
        return Call.Model.Compilation.CreateTupleTypeSymbol(
            [.. left.Select(element => element.Type)],
            [.. left.Select(element => element.IsExplicitlyNamedTupleElement ? element.Name : null)],
            elementNullableAnnotations: [.. left.Select(element => element.NullableAnnotation)]);
    }

    ITypeSymbol TypeOfVar(ITypeSymbol type, SyntaxNode place)
        => type.IsReferenceType && Call.Model.GetNullableContext(place.SpanStart).AnnotationsEnabled() ? type.WithNullableAnnotation(NullableAnnotation.Annotated) : type;

    bool IsDiscarded(SyntaxNode target, CancellationToken cancellationToken) => target switch
    {
        DiscardDesignationSyntax or DeclarationExpressionSyntax { Designation: DiscardDesignationSyntax } => true,
        IdentifierNameSyntax name => Call.Model.GetSymbolInfo(name, cancellationToken).Symbol is IDiscardSymbol,
        _ => false,
    };

    ILocalSymbol? VariableIn(SyntaxNode target, CancellationToken cancellationToken)
        => (target switch
        {
            SingleVariableDesignationSyntax or DeclarationExpressionSyntax { Designation: SingleVariableDesignationSyntax } => Call.Model.GetDeclaredSymbol(target is DeclarationExpressionSyntax declaration ? declaration.Designation : target, cancellationToken),
            IdentifierNameSyntax name => Call.Model.GetSymbolInfo(name, cancellationToken).Symbol,
            _ => null,
        }) as ILocalSymbol is { IsRef: false } local ? local : null;

    /// <summary>Evaluating these does nothing, so it makes no difference that a deconstruction does it at another time.</summary>
    bool CanReceiveAlone(SyntaxNode target, CancellationToken cancellationToken)
        => IsDiscarded(target, cancellationToken)
            || target is SingleVariableDesignationSyntax or DeclarationExpressionSyntax { Designation: SingleVariableDesignationSyntax }
            || (target is IdentifierNameSyntax or MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax }
                && Call.Model.GetSymbolInfo(target, cancellationToken).Symbol is ILocalSymbol { IsRef: false } or IParameterSymbol { RefKind: RefKind.None } or IFieldSymbol { IsStatic: false, RefKind: RefKind.None });

    /// <summary>Any use of the variable but an assignment of its own; for one that is declared at the target, any use at all, as the declaration goes away.</summary>
    SyntaxNode? FindUse(ILocalSymbol variable, SyntaxNode target, CancellationToken cancellationToken)
    {
        var isDeclaredHere = target is not IdentifierNameSyntax;
        return target.SyntaxTree.GetRoot(cancellationToken).DescendantNodes().OfType<IdentifierNameSyntax>()
            .Where(name => name.Identifier.ValueText == variable.Name && name != target && SymbolEqualityComparer.Default.Equals(Call.Model.GetSymbolInfo(name, cancellationToken).Symbol, variable))
            .FirstOrDefault(name => isDeclaredHere || !IsOnlyAssigned(name));
    }

    static bool IsOnlyAssigned(IdentifierNameSyntax name)
        => name.Parent is AssignmentExpressionSyntax { RawKind: (int)SyntaxKind.SimpleAssignmentExpression, Parent: ExpressionStatementSyntax, Right: not RefExpressionSyntax } assignment && assignment.Left == name;
}
