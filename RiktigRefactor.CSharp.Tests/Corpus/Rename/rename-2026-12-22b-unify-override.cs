// ATTACK a M
// ATTACK b M
// ATTACK c M
// ATTACK d M
using System;
class A<T> { public virtual string M(T t) => "A.M(T)"; }
class B1<U> : A<int> { public virtual string /*@a*/N(U u) => "B1.N(U)"; }
class C1 : B1<int> { }
class D1 : C1 { public override string M(int t) => "D1.M"; }
class B2<U> : A<U> { public virtual string /*@b*/N(int u) => "B2.N(int)"; }
class C2 : B2<int> { }
class D2 : C2 { public override string M(int t) => "D2.M"; }
abstract class A3<T> { public abstract string M(T t); }
abstract class B3<U> : A3<int> { public virtual string /*@c*/N(U u) => "B3.N(U)"; }
class C3 : B3<string> { public override string M(int t) => "C3.M"; }
class A4<T, U> { public virtual string M(T t) => "A4.M(T)"; public virtual string /*@d*/N(U u) => "A4.N(U)"; }
class C4 : A4<int, string> { public override string M(int t) => "C4.M"; }
class P
{
    static void Main()
    {
        var d1 = new D1(); Console.WriteLine($"{((A<int>)d1).M(1)} {((B1<int>)d1).N(1)}");
        var d2 = new D2(); Console.WriteLine($"{((A<int>)d2).M(1)} {((B2<int>)d2).N(1)}");
        var c3 = new C3(); Console.WriteLine($"{((A3<int>)c3).M(1)} {c3.N("s")}");
        var c4 = new C4(); Console.WriteLine($"{((A4<int, string>)c4).M(1)} {c4.N("s")}");
    }
}
