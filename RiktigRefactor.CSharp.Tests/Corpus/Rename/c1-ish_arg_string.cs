// ATTACK a lg
using System.Runtime.CompilerServices;
[InterpolatedStringHandler] ref struct H { public H(int l, int f, P p) { System.Console.WriteLine("ctor with P"); } public H(int l, int f) { System.Console.WriteLine("ctor plain"); } public void AppendLiteral(string s) { } public void AppendFormatted<T>(T t) { } }
class P { void Log(P /*@a*/logger, [InterpolatedStringHandlerArgument("logger")] H h) { }
  static void Main() { var p = new P(); p.Log(p, $"x{1}"); } }
