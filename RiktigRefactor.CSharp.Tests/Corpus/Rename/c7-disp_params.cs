// ATTACK a M
interface I { void M(params int[] x) { System.Console.WriteLine("I.M"); } }
class D : I { public void /*@a*/N(int[] x) { System.Console.WriteLine("D.N"); } }
class P { static void Main() { ((I)new D()).M(1); new D().N(new[] { 1 }); } }
