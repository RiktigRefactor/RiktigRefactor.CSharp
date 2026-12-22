// ATTACK a M
interface I { void M(ref int x); }
class B : I { public void M(ref int x) { System.Console.WriteLine("B.M"); } }
class D : B, I { public virtual void /*@a*/N(out int x) { x = 0; System.Console.WriteLine("D.N"); } }
class P { static void Main() { int v = 0; ((I)new D()).M(ref v); new D().N(out v); } }
