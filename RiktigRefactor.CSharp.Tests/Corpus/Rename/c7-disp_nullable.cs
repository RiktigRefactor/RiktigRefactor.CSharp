// ATTACK a M
interface I { void M(string? x) { System.Console.WriteLine("I.M"); } }
class D : I { public void /*@a*/N(string x) { System.Console.WriteLine("D.N"); } }
class P { static void Main() { ((I)new D()).M(""); new D().N(""); } }
