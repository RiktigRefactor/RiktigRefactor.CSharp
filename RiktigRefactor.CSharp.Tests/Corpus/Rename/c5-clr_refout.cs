// ATTACK a M
// ATTACK b M
interface I { void M(ref int x) { System.Console.WriteLine("I.M"); } }
class D : I { public virtual void /*@a*/N(out int x) { x = 0; System.Console.WriteLine("D.N"); } }
class B { public virtual void /*@b*/N(out int x) { x = 0; System.Console.WriteLine("B.N"); } }
class D2 : B, I { }
class P { static void Main() { int v = 0; ((I)new D()).M(ref v); ((I)new D2()).M(ref v); new D().N(out v); new D2().N(out v); } }
