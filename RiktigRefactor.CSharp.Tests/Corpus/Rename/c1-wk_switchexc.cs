// ATTACK a MySwitchException
// ATTACK b CompilerServicesX
namespace System.Runtime./*@b*/CompilerServices { class /*@a*/SwitchExpressionException : System.Exception { public SwitchExpressionException() { } public SwitchExpressionException(object o) { } } }
class P { static void Main() { int x = 5; try { var s = x switch { 1 => "a" }; } catch (System.Exception e) { System.Console.WriteLine(e.GetType().BaseType); } } }
