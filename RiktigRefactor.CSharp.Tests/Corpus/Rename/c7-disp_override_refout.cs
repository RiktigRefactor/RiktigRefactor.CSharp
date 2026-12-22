// ATTACK a M
abstract class A { public virtual void M(ref int x) { System.Console.WriteLine("A.M"); } }
class B : A { public void /*@a*/N(out int x) { x = 0; System.Console.WriteLine("B.N"); } }
class P { static void Main() { int v = 0; A a = new B(); a.M(ref v); new B().N(out v); new B().M(ref v); } }
