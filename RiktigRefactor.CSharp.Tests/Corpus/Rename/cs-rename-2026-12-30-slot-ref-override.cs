// ATTACK a M
using System;
class A { public virtual void M(ref int x) => Console.WriteLine("A"); }
class B : A { public virtual void /*@a*/N(out int x) { x = 1; Console.WriteLine("B"); } }
class C : B { public override void M(ref int x) => Console.WriteLine("C"); }
class P { static void Main() { A a = new C(); int i = 0; a.M(ref i); ((B)a).N(out i); } }
