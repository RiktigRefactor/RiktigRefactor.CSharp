// ATTACK a cond
// ATTACK b c2
using System.Runtime.CompilerServices;
class P { const string K = "c" + "2";
  static void C1(bool /*@a*/x, [CallerArgumentExpression("co" + "nd")] string? e = null) => System.Console.WriteLine(e ?? "null");
  static void C2(bool /*@b*/y, [CallerArgumentExpression(K)] string? e = null) => System.Console.WriteLine(e ?? "null");
  static void Main() { C1(1 + 1 == 2); C2(true); } }
