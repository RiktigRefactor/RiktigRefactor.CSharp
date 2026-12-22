// ATTACK a OverloadResolutionPriorityAttribute
namespace System.Runtime.CompilerServices { [System.AttributeUsage(System.AttributeTargets.Method)] class /*@a*/PrioAttribute : System.Attribute { public PrioAttribute(int p) { } } }
class P { [System.Runtime.CompilerServices.Prio(1)] static string F(object o) => "object"; static string F(int i) => "int"; static void Main() { System.Console.WriteLine(F(1)); } }
