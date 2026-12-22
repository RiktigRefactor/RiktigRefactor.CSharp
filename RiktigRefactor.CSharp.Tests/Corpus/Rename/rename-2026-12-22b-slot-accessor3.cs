// ATTACK a get_X
// ATTACK b X
// ATTACK c add_E
// ATTACK d get_X
// ATTACK e X
using System;
interface I { int X { get; } event Action E; }
class A { public virtual int X => 1; public virtual event Action E { add { Console.WriteLine("A.add"); } remove { } } }
class B : A { public virtual int /*@a*/Foo() => 2; public virtual void /*@c*/Bar(Action value) => Console.WriteLine("B.Bar"); }
class C : B, I { }
interface J { int get_X(); }
class A2 { public virtual int get_X() => 1; }
class B2 : A2 { public virtual int /*@b*/Y => 2; }
class C2 : B2, J { }
class A3 { public int X => 1; }
class B3 : A3 { public virtual int /*@d*/Foo() => 2; }
class C3 : B3, I { public event Action E { add { } remove { } } }
class B4 : A2 { public int /*@e*/Y => 2; }
class C4 : B4, J { }
class P
{
    static void Main()
    {
        I i = new C(); Console.WriteLine(i.X); i.E += Main;
        J j = new C2(); Console.WriteLine(j.get_X());
        I k = new C3(); Console.WriteLine(k.X);
        J l = new C4(); Console.WriteLine(l.get_X());
    }
}
