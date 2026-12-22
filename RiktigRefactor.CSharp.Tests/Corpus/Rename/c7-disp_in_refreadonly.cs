// ATTACK a M
interface I { void M(in int x) { System.Console.WriteLine("I.M"); } }
class D : I { public void /*@a*/N(ref readonly int x) { System.Console.WriteLine("D.N"); } }
class P { static void Main() { int v = 0; ((I)new D()).M(in v); new D().N(in v); } }
