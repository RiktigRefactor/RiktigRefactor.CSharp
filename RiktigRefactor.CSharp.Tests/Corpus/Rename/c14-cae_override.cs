// ATTACK a c
// ATTACK b c
using System.Runtime.CompilerServices;
abstract class B { public abstract void M(bool /*@a*/cond, [CallerArgumentExpression("cond")] string? e = null); }
class D : B { public override void M(bool /*@b*/cond, [CallerArgumentExpression("cond")] string? e = null) => System.Console.WriteLine(e ?? "null"); }
interface I { void Q(bool cond, [CallerArgumentExpression("cond")] string? e = null); }
class P { static void Main() { B b = new D(); b.M(1 == 1); new D().M(2 == 2); } }
