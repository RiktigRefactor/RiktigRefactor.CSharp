using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Decides whether evaluating an expression has no observable effect, cannot fail, and gives the same value whatever else runs in the same statement.
/// Only literals, `this` of a class, type names, constants, and reads of locals and parameters that nothing can write count.
/// An `in` parameter does not: it refers to a variable of the caller, which other code can write under its own name.
/// Neither does a parameter of a primary constructor, which every member of its type can write.
/// </summary>
public class StableExpressions
{
    readonly SemanticModel _model;
    readonly SyntaxNode _member;
    readonly HashSet<ISymbol> _symbolsThatMayBeWrittenElsewhere = new(SymbolEqualityComparer.Default);

    public StableExpressions(SemanticModel model, SyntaxNode member)
    {
        this._model = model;
        this._member = member;
        CollectSymbolsThatMayBeWrittenElsewhere();
    }

    /// <summary>True if a read of <paramref name="expression"/> is stable while <paramref name="evaluated"/> runs.</summary>
    public bool IsStable(ExpressionSyntax expression, SyntaxNode evaluated)
        => expression switch
        {
            LiteralExpressionSyntax or PredefinedTypeSyntax or TypeOfExpressionSyntax or DefaultExpressionSyntax => true,
            ThisExpressionSyntax => this._model.GetTypeInfo(expression).Type is { IsReferenceType: true },
            ParenthesizedExpressionSyntax parenthesized => IsStable(parenthesized.Expression, evaluated),
            PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression or (int)SyntaxKind.UnaryPlusExpression } unary => unary.Operand is LiteralExpressionSyntax,
            IdentifierNameSyntax or MemberAccessExpressionSyntax => IsStableName(expression, evaluated),
            _ => false,
        };

    bool IsStableName(ExpressionSyntax name, SyntaxNode evaluated)
        => this._model.GetSymbolInfo(name).Symbol switch
        {
            ITypeSymbol or INamespaceSymbol or IMethodSymbol => true,
            IFieldSymbol { IsConst: true } => true,
            ILocalSymbol { IsRef: false } local => IsStableVariable(local, name, evaluated),
            IParameterSymbol { RefKind: RefKind.None } parameter when !IsOfPrimaryConstructor(parameter) => IsStableVariable(parameter, name, evaluated),
            _ => false,
        };

    static bool IsOfPrimaryConstructor(IParameterSymbol parameter)
        => parameter.ContainingSymbol is IMethodSymbol { MethodKind: MethodKind.Constructor } constructor
            && constructor.DeclaringSyntaxReferences.Any(reference => reference.GetSyntax() is TypeDeclarationSyntax);

    bool IsStableVariable(ISymbol variable, ExpressionSyntax read, SyntaxNode evaluated)
    {
        if (read is MemberAccessExpressionSyntax || this._symbolsThatMayBeWrittenElsewhere.Contains(variable))
        {
            return false;
        }

        var flow = this._model.AnalyzeDataFlow(evaluated);
        if (flow is null || !flow.Succeeded || flow.WrittenInside.Contains(variable, SymbolEqualityComparer.Default) || (flow.Captured.Contains(variable, SymbolEqualityComparer.Default) && flow.WrittenOutside.Contains(variable, SymbolEqualityComparer.Default)))
        {
            return false;
        }

        return variable is IParameterSymbol || flow.DefinitelyAssignedOnEntry.Contains(variable, SymbolEqualityComparer.Default);
    }

    /// <summary>A variable a lambda or local function writes, or that is passed by reference or has its address taken, can change while any call runs.</summary>
    void CollectSymbolsThatMayBeWrittenElsewhere()
    {
        foreach (var node in this._member.DescendantNodes())
        {
            switch (node)
            {
                case AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax:
                    AddWrittenIn(node);
                    break;
                case ArgumentSyntax { RefKindKeyword.RawKind: not (int)SyntaxKind.None } argument:
                    AddReferencedVariable(argument.Expression);
                    break;
                case PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.AddressOfExpression } addressOf:
                    AddReferencedVariable(addressOf.Operand);
                    break;
                case RefExpressionSyntax refExpression:
                    AddReferencedVariable(refExpression.Expression);
                    break;
                case IdentifierNameSyntax name when this._model.GetOperation(name) is ILocalReferenceOperation or IParameterReferenceOperation && (UnwrittenReferences.MayPassReference(this._model.GetOperation(name)!) || UnwrittenReferences.PassesVariableToWrite(this._model.GetOperation(name)!)):
                    AddReferencedVariable(name);
                    break;
                case SingleVariableDesignationSyntax variable when ReferencesPassed.MayOutliveDeconstruct(this._model, variable, CancellationToken.None):
                    this._symbolsThatMayBeWrittenElsewhere.Add(this._model.GetDeclaredSymbol(variable)!);
                    break;
            }
        }
    }

    void AddWrittenIn(SyntaxNode function)
    {
        var body = function switch
        {
            AnonymousFunctionExpressionSyntax lambda => (SyntaxNode?)lambda.Body,
            LocalFunctionStatementSyntax local => (SyntaxNode?)local.Body ?? local.ExpressionBody?.Expression,
            _ => null,
        };
        if (body is null)
        {
            return;
        }

        var flow = body is ExpressionSyntax expression ? this._model.AnalyzeDataFlow(expression) : this._model.AnalyzeDataFlow((StatementSyntax)body);
        foreach (var written in flow?.WrittenInside ?? [])
        {
            this._symbolsThatMayBeWrittenElsewhere.Add(written);
        }
    }

    void AddReferencedVariable(ExpressionSyntax expression)
    {
        if (this._model.GetSymbolInfo(expression).Symbol is { } symbol)
        {
            this._symbolsThatMayBeWrittenElsewhere.Add(symbol);
        }
    }
}
