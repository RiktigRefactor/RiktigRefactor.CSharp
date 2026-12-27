// ATTACK a Make
// ATTACK b Make
using System;
class A { public virtual object Make() => "A"; public virtual object Make<T>() => "AT"; }
class B : A { public override string Make() => "B"; public virtual string /*@a*/Build() => "Bb"; public virtual string /*@b*/Build<T>() => "BT"; }
class C : B { public override string Build() => "Cb"; public override string Build<T>() => "CT"; }
class P { static void Main() { A a = new C(); Console.WriteLine(a.Make() + "" + a.Make<int>()); B b = new C(); Console.WriteLine(b.Make() + b.Build() + b.Build<int>()); } }
