// ATTACK a M
using System;
class A { public virtual object M() => "A"; }
class B : A { public override string M() => "B"; }
class C : B { public virtual object /*@a*/N() => "C"; }
class P { static void Main() { A a = new C(); Console.WriteLine(a.M()); } }
