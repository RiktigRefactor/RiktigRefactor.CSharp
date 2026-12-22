// ATTACK a lg
using System.Runtime.CompilerServices;
[InterpolatedStringHandler] ref struct H { public H(int l, int f, P p) { System.Console.WriteLine("ctor with P"); } public H(int l, int f) { System.Console.WriteLine("ctor plain"); } public void AppendLiteral(string s) { } public void AppendFormatted<T>(T t) { } }
static class X { extension(P /*@a*/logger) { public void Log([InterpolatedStringHandlerArgument("logger")] H h) { } } }
class P { static void Main() { var p = new P(); p.Log($"x{1}"); } }
