// ATTACK a M
using System;
class A<T> { public virtual void M(T x) => Console.WriteLine("A"); }
class B<T> : A<T> { public virtual void /*@a*/N(string x) => Console.WriteLine("B"); }
class C : B<string> { }
class P { static void Main() { A<string> b = new C(); b.M(""); ((B<string>)b).N(""); } }
