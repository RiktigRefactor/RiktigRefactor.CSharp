using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

public static class RunTimeBinding
{
    /// <summary>True for an operand of a call, operator or conversion that the runtime binds, which converts a constant in more ways than a variable of its type.</summary>
    public static bool SeesWhetherConstant(SemanticModel model, ExpressionSyntax operand, CancellationToken cancellationToken)
    {
        for (var operation = model.GetOperation(operand, cancellationToken)?.Parent; operation is not null and not IBlockOperation; operation = operation.Parent)
        {
            if (operation.Type is IDynamicTypeSymbol || operation.Kind is OperationKind.DynamicInvocation or OperationKind.DynamicObjectCreation or OperationKind.DynamicIndexerAccess or OperationKind.DynamicMemberReference)
            {
                return true;
            }
        }

        return false;
    }
}
