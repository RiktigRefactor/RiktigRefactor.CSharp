// ATTACK a F
// ATTACK b F
// ATTACK c M
// ATTACK d F
// ATTACK e F
using System;
class A<T> { public virtual string F(T t) => "A.F(T)"; }
class B<T, U> : A<T> { public virtual string /*@a*/G(U u) => "B.G(U)"; }
class C : B<int, int> { public override string F(int t) => "C.F"; }
class B2<U> : A<int> { public virtual string /*@b*/G(U u) => "B2.G(U)"; }
class C2 : B2<int> { public override string F(int t) => "C2.F"; }
interface I<T> { string M(T t); }
class X<T> : I<int> { public virtual string M(int t) => "X.M(int)"; public virtual string /*@c*/N(T t) => "X.N(T)"; }
class Y : X<int> { }
class Z : X<int>, I<int> { }
class A3 { public virtual string F<T>(T t) => "A3.F<T>"; }
class B3 : A3 { public virtual string /*@d*/G<T, U>(T t) => "B3.G<T,U>"; public virtual string /*@e*/G2<U>(U t) where U : class => "B3.G2"; }
class C3 : B3 { public override string F<T>(T t) => "C3.F"; }
class P
{
    static void Main()
    {
        C c = new C(); Console.WriteLine($"{((A<int>)c).F(1)} {((B<int, int>)c).G(1)}");
        C2 c2 = new C2(); Console.WriteLine($"{((A<int>)c2).F(1)} {((B2<int>)c2).G(1)}");
        Console.WriteLine($"{((I<int>)new Y()).M(1)} {((I<int>)new Z()).M(1)} {new Y().N(1)}");
        C3 c3 = new C3(); Console.WriteLine($"{((A3)c3).F(1)} {((B3)c3).G<int, int>(1)} {((B3)c3).G2("")}");
    }
}
