using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.IntroduceParameter;

public record Selection(Solution Solution, SemanticModel Model, ExpressionSyntax Expression, FileRange Location);
