// ATTACK a F
// ATTACK b F
// ATTACK c G
// ATTACK d F
using System;
class A { public virtual object F() => "A.F"; public virtual object G() => "A.G"; }
class B : A { public virtual string /*@a*/H() => "B.H"; public virtual object /*@b*/H2() => "B.H2"; }
class C : B { public override string F() => "C.F"; public override object G() => "C.G"; }
class D : C { public virtual string /*@c*/J() => "D.J"; public virtual object /*@d*/J2() => "D.J2"; }
class E : D { public override string F() => "E.F"; public override object G() => "E.G"; }
class P
{
    static void Main()
    {
        E e = new E(); A a = e; B b = e; C c = e; D d = e;
        Console.WriteLine($"{a.F()} {a.G()} {b.H()} {b.H2()} {c.F()} {c.G()} {d.J()} {d.J2()} {e.F()}");
        C c2 = new C(); a = c2; b = c2;
        Console.WriteLine($"{a.F()} {a.G()} {b.H()} {b.H2()} {c2.F()}");
    }
}
