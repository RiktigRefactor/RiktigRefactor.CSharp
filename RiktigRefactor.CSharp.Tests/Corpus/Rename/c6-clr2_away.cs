// ATTACK a N
// ATTACK b Q
interface I { void /*@b*/M(ref int x) { System.Console.WriteLine("I.M"); } }
class D : I { public virtual void /*@a*/M(out int x) { x = 0; System.Console.WriteLine("D.M"); } }
class P { static void Main() { int v = 0; ((I)new D()).M(ref v); new D().M(out v); } }
