// ATTACK a Exp
// ATTACK b Cond
namespace System.Runtime.CompilerServices { [System.AttributeUsage(System.AttributeTargets.Parameter)] sealed class CallerArgumentExpressionAttribute : System.Attribute { public CallerArgumentExpressionAttribute(string /*@b*/parameterName) { ParameterName = parameterName; } public string /*@a*/ParameterName { get; } } }
class P { static void F(bool c, [System.Runtime.CompilerServices.CallerArgumentExpression("c")] string s = "dflt") => System.Console.WriteLine(s); static void Main() { F(1 == 1); } }
