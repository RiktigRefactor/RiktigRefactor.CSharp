// ATTACK a c
// ATTACK b j
// ATTACK c k
using System.Runtime.CompilerServices;
delegate string? D(bool /*@a*/cond, [CallerArgumentExpression("cond")] string? e = null);
class C { public string? this[int /*@b*/i, [CallerArgumentExpression("i")] string? e = null] => e; public C(int /*@c*/q, [CallerArgumentExpression("q")] string? e = null) { System.Console.WriteLine(e); } }
class P { static void Main() { D d = (c, e) => e; System.Console.WriteLine(d(1 == 1) + new C(7 * 6)[1 + 2]); } }
