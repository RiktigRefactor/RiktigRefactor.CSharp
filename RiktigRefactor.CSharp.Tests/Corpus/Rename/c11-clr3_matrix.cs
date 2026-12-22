// ATTACK a M1
// ATTACK b M2
// ATTACK c M3
// ATTACK d M4
// ATTACK e M5
interface I { void M1(ref int x) { System.Console.WriteLine("I.M1"); } void M2(in int x) { System.Console.WriteLine("I.M2"); } void M3(out int x) { x = 0; System.Console.WriteLine("I.M3"); } void M4(ref readonly int x) { System.Console.WriteLine("I.M4"); } void M5(ref int x) { System.Console.WriteLine("I.M5"); } }
class D : I { public virtual void /*@a*/N1(ref readonly int x) { System.Console.WriteLine("D.N1"); } public virtual void /*@b*/N2(ref int x) { System.Console.WriteLine("D.N2"); } public virtual void /*@c*/N3(ref int x) { System.Console.WriteLine("D.N3"); } public virtual void /*@d*/N4(out int x) { x = 0; System.Console.WriteLine("D.N4"); } public virtual void /*@e*/N5(in int x) { System.Console.WriteLine("D.N5"); } }
class P { static void Main() { int v = 0; I i = new D(); i.M1(ref v); i.M2(in v); i.M3(out v); i.M4(in v); i.M5(ref v); var d = new D(); d.N1(in v); d.N2(ref v); d.N3(ref v); d.N4(out v); d.N5(in v); } }
