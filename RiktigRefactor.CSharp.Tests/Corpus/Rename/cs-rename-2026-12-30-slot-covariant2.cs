// ATTACK a M
using System;
class A { public virtual object M() => "A"; }
class B : A { public virtual string /*@a*/N() => "B"; }
class C : B { }
class P { static void Main() { A a = new C(); Console.WriteLine(a.M()); } }
