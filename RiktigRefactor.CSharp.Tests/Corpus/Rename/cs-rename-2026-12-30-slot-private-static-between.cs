// ATTACK a M
using System;
class P { static void Main() { A x = new C(); x.M(); } }
class A { public virtual void M() => Console.WriteLine("A"); }
class B : A { private static void /*@a*/N() => Console.WriteLine("B"); }
class C : B { public override void M() => Console.WriteLine("C"); }
