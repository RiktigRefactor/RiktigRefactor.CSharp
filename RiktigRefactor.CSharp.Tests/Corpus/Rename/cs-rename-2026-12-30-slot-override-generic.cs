// ATTACK a M
using System;
class B<T> { public virtual void M(T x) => Console.WriteLine("BT"); public virtual void /*@a*/N(int x) => Console.WriteLine("Bint"); }
class D : B<int> { public override void M(int x) => Console.WriteLine("D"); }
class P { static void Main() { B<int> b = new D(); b.M(1); b.N(1); } }
