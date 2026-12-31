// ATTACK a M
using System;
class A { public virtual void M(ref int x) => Console.WriteLine("A"); public virtual void /*@a*/N(in int x) { Console.WriteLine("Ain"); } }
class C : A { public override void M(ref int x) => Console.WriteLine("C"); }
class P { static void Main() { A a = new C(); int i = 0; a.M(ref i); a.N(in i); } }
