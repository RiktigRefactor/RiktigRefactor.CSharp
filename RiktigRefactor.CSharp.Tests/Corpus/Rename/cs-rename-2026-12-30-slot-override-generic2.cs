// ATTACK a M
using System;
class A<T> { public virtual void M(T x) => Console.WriteLine("A"); }
class B<T> : A<T> { public virtual void /*@a*/N(string x) => Console.WriteLine("B"); }
class D : B<string> { public override void M(string x) => Console.WriteLine("D"); }
class P { static void Main() { A<string> b = new D(); b.M(""); ((B<string>)b).N(""); } }
