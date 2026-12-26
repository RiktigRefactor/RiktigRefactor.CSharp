using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Extraction;

namespace RiktigRefactor.CSharp.ExtractMethod;

/// <summary>
/// Finds the type parameters of the methods and local functions around the selection that the new method must declare again.
/// A type parameter that is missed makes the result fail to compile or to verify, so missing one refuses and never changes behavior.
/// </summary>
public static class MethodTypeParameters
{
    /// <remarks>A range variable of a query has no type to ask for, and a selection that uses one from outside is refused later.</remarks>
    public static IReadOnlyList<ITypeParameterSymbol> Find(SemanticModel model, ExtractionPlan plan, IMethodSymbol enclosingMethod, IReadOnlyList<SyntaxNode> nestedFunctions, CancellationToken cancellationToken)
    {
        var available = nestedFunctions.OfType<LocalFunctionStatementSyntax>()
            .Select(localFunction => model.GetDeclaredSymbol(localFunction, cancellationToken))
            .OfType<IMethodSymbol>()
            .Append(enclosingMethod)
            .SelectMany(method => method.TypeParameters)
            .ToHashSet<ITypeParameterSymbol>(SymbolEqualityComparer.Default);
        if (available.Count == 0)
        {
            return [];
        }

        var operations = ExtractionPlanner.Operations(model, plan.Selection, cancellationToken).ToList();
        var mentioned = new HashSet<ITypeParameterSymbol>(SymbolEqualityComparer.Default);
        var types = NamedIn(model, plan.Selection, cancellationToken)
            .Concat(plan.VariablesFromOutside.Concat(plan.VariablesReturned).Where(variable => variable is ILocalSymbol or IParameterSymbol).Select(ExtractionPlan.TypeOf))
            .Append(plan.ExpressionType)
            .Append(plan.ReturnOfFunction?.ValueType)
            .Concat(operations.SelectMany(TypesUsedBy));
        foreach (var type in types)
        {
            Collect(type, available, mentioned);
        }

        // The compiler caches the delegate of a lambda or method group once for each set of type arguments of the method it is in, so the new method must have them all.
        if (operations.Any(operation => operation is IAnonymousFunctionOperation or IDelegateCreationOperation or IMethodReferenceOperation or ILocalFunctionOperation))
        {
            mentioned.UnionWith(available);
        }

        return [.. mentioned.OrderBy(parameter => parameter.Locations.FirstOrDefault()?.SourceSpan.Start ?? int.MaxValue)];
    }

    /// <summary>The `where` clause that gives a type parameter of the new method the constraints of <paramref name="parameter"/>, or nothing when it has none.</summary>
    /// <param name="display">How to write a type; the comparison after the change passes one that does not depend on the place.</param>
    public static (int Count, string Text) Constraints(ITypeParameterSymbol parameter, Func<ITypeSymbol, string> display)
    {
        var constraints = new List<string>();
        if (parameter.HasUnmanagedTypeConstraint)
        {
            constraints.Add("unmanaged");
        }
        else if (parameter.HasValueTypeConstraint)
        {
            constraints.Add("struct");
        }
        else if (parameter.HasReferenceTypeConstraint)
        {
            constraints.Add(parameter.ReferenceTypeConstraintNullableAnnotation == NullableAnnotation.Annotated ? "class?" : "class");
        }
        else if (parameter.HasNotNullConstraint)
        {
            constraints.Add("notnull");
        }

        constraints.AddRange(parameter.ConstraintTypes.Select(display));
        if (parameter.HasConstructorConstraint && !parameter.HasValueTypeConstraint)
        {
            constraints.Add("new()");
        }

        return (constraints.Count, constraints.Count == 0 ? string.Empty : $" where {ExtractedCodeText.Escape(parameter.Name)} : {string.Join(", ", constraints)}");
    }

    static IEnumerable<ITypeSymbol?> NamedIn(SemanticModel model, SelectedCode selection, CancellationToken cancellationToken)
        => selection.TopLevelNodes
            .SelectMany(node => node.DescendantNodesAndSelf())
            .OfType<IdentifierNameSyntax>()
            .Select(name => model.GetSymbolInfo(name, cancellationToken).Symbol)
            .OfType<ITypeParameterSymbol>();

    static IEnumerable<ITypeSymbol?> TypesUsedBy(IOperation operation)
    {
        yield return operation.Type;
        var symbol = operation switch
        {
            IInvocationOperation invocation => invocation.TargetMethod,
            IObjectCreationOperation creation => creation.Constructor,
            IMemberReferenceOperation member => member.Member,
            _ => null,
        };
        yield return symbol?.ContainingType;
        foreach (var typeArgument in (symbol as IMethodSymbol)?.TypeArguments ?? [])
        {
            yield return typeArgument;
        }

        var operand = operation switch
        {
            ITypeOfOperation typeOf => typeOf.TypeOperand,
            ISizeOfOperation sizeOf => sizeOf.TypeOperand,
            IIsTypeOperation isType => isType.TypeOperand,
            IDeclarationPatternOperation pattern => pattern.MatchedType,
            ITypePatternOperation pattern => pattern.MatchedType,
            IDefaultValueOperation defaultValue => defaultValue.Type,
            _ => null,
        };
        yield return operand;
    }

    /// <summary>Adds the type parameters in <paramref name="type"/>, and those their constraints mention.</summary>
    static void Collect(ITypeSymbol? type, HashSet<ITypeParameterSymbol> available, HashSet<ITypeParameterSymbol> mentioned)
    {
        switch (type)
        {
            case ITypeParameterSymbol parameter when available.Contains(parameter) && mentioned.Add(parameter):
                foreach (var constraint in parameter.ConstraintTypes)
                {
                    Collect(constraint, available, mentioned);
                }

                break;
            case IArrayTypeSymbol array:
                Collect(array.ElementType, available, mentioned);
                break;
            case IPointerTypeSymbol pointer:
                Collect(pointer.PointedAtType, available, mentioned);
                break;
            case INamedTypeSymbol named:
                foreach (var argument in named.TypeArguments)
                {
                    Collect(argument, available, mentioned);
                }

                Collect(named.ContainingType, available, mentioned);
                break;
        }
    }
}
