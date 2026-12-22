// ATTACK a v
// ATTACK b value
using System.Runtime.CompilerServices;
class P { static void Check(bool /*@a*/cond, bool /*@b*/other = false, [CallerArgumentExpression("cond")] string? e = null, [CallerArgumentExpression("value")] string? e2 = null) => System.Console.WriteLine((e ?? "null") + "|" + (e2 ?? "null"));
  static void Main() { Check(1 + 1 == 2); } }
