// ATTACK a M
// ATTACK b M2
interface I { void M(in int x) { System.Console.WriteLine("I.M"); } void M2(ref int x) { System.Console.WriteLine("I.M2"); } }
class D : I { public void /*@a*/N(ref int x) { System.Console.WriteLine("D.N"); } public void /*@b*/N2(in int x) { System.Console.WriteLine("D.N2"); } }
class P { static void Main() { int v = 0; I i = new D(); i.M(in v); i.M2(ref v); new D().N(ref v); new D().N2(in v); } }
