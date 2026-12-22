// ATTACK a X
// ATTACK b get_Y
// ATTACK c Y
using System;
class A { public virtual int get_X() => 1; }
class B : A { public virtual int /*@a*/Y => 2; }
class C : B { public override int /*@b*/get_X() => 3; }
class D : C { public virtual int /*@c*/Z => 4; }
class E : D { public override int Y => 5; }
class P
{
    static void Main()
    {
        var c = new C();
        Console.WriteLine($"{((A)c).get_X()} {((B)c).Y} {c.get_X()}");
        var e = new E();
        Console.WriteLine($"{((A)e).get_X()} {((B)e).Y} {((D)e).Z} {e.Y}");
    }
}
