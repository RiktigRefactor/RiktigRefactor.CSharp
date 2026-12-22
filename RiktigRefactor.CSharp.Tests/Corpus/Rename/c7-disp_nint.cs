// ATTACK a M
interface I { void M(nint x) { System.Console.WriteLine("I.M"); } }
class D : I { public void /*@a*/N(System.IntPtr x) { System.Console.WriteLine("D.N"); } }
class P { static void Main() { ((I)new D()).M(1); new D().N(1); } }
