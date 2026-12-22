// ATTACK a c
// ATTACK b other
using System.Runtime.CompilerServices;
static class X { extension(bool /*@a*/cond) { public void Check(int /*@b*/n = 0, [CallerArgumentExpression("cond")] string? e = null, [CallerArgumentExpression("other")] string? e2 = null) => System.Console.WriteLine((e ?? "null") + "|" + (e2 ?? "null")); } }
class P { static void Main() { (1 + 1 == 2).Check(3 * 4); } }
