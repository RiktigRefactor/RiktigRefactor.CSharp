// ATTACK a M
// ATTACK b M2
interface I<T> { void M(T x) { System.Console.WriteLine("I.M"); } void M2(T x) { System.Console.WriteLine("I.M2"); } }
class B<U> { public void /*@b*/N2(U x) { System.Console.WriteLine("B.N2"); } }
class D : B<int>, I<int> { public void /*@a*/N(int x) { System.Console.WriteLine("D.N"); } }
class P { static void Main() { I<int> i = new D(); i.M(1); i.M2(1); new D().N(1); new D().N2(1); } }
