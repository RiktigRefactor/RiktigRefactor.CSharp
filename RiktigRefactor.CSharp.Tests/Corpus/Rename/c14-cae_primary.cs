// ATTACK a c
// ATTACK b c
using System.Runtime.CompilerServices;
class C(bool /*@a*/cond, [CallerArgumentExpression("cond")] string? e = null) { public string? E = e; public bool B = cond; }
record R(bool /*@b*/Cond, [CallerArgumentExpression("Cond")] string? E = null);
class P { static void Main() { System.Console.WriteLine(new C(1 == 1).E + new R(2 == 2).E); } }
