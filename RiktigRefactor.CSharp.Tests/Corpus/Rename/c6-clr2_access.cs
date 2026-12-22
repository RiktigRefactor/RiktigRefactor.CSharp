// ATTACK a M
// ATTACK b M2
// ATTACK c M3
interface I { void M() { System.Console.WriteLine("I.M"); } void M2() { System.Console.WriteLine("I.M2"); } void M3() { System.Console.WriteLine("I.M3"); } }
class D : I { internal virtual void /*@a*/N() { System.Console.WriteLine("D.N"); } protected virtual void /*@b*/N2() { System.Console.WriteLine("D.N2"); } protected internal virtual void /*@c*/N3() { System.Console.WriteLine("D.N3"); } public void Go() { N(); N2(); N3(); } }
class P { static void Main() { I i = new D(); i.M(); i.M2(); i.M3(); new D().Go(); } }
