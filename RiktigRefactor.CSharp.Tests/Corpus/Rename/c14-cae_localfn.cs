// ATTACK a c
// ATTACK b d
using System.Runtime.CompilerServices;
class P { static void Main() { void L(bool /*@a*/cond, [CallerArgumentExpression("cond")] string? e = null) => System.Console.WriteLine(e ?? "null"); L(1 == 1);
  static void S(bool /*@b*/x, [CallerArgumentExpression(nameof(x))] string? e = null) => System.Console.WriteLine(e ?? "null"); S(3 == 3); } }
