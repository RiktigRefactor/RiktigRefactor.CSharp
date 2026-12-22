// ATTACK a M
interface I { void M(ref int x) { System.Console.WriteLine("I.M"); } }
class D : I { public void /*@a*/N(out int x) { x = 0; System.Console.WriteLine("D.N"); } }
class P { static void Main() { int v = 0; ((I)new D()).M(ref v); new D().N(out v); } }
