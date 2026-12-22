// ATTACK a N
// ATTACK b N
// ATTACK c M
// ATTACK d M
using System;
interface I { string M(int i); }
interface IG<T> { string M(T t); string /*@c*/N(int i); }
class B1<T> { public virtual string M(T t) => "B1.M(T)"; public virtual string /*@a*/M(int i) => "B1.M(int)"; }
class D1 : B1<int>, I { }
class B2<T> { public virtual string /*@b*/M(T t) => "B2.M(T)"; public virtual string M(int i) => "B2.M(int)"; }
class D2 : B2<int>, I { }
class C3 : IG<int> { string IG<int>.M(int t) => "C3 explicit"; public string N(int i) => "C3.N"; }
interface IH<T, U> { string M(T t) => "IH.M(T)"; string /*@d*/N(U u) => "IH.N(U)"; }
class C4 : IH<int, int> { public string M(int x) => "C4.M"; }
class P
{
    static string CallM<T, U>(IH<T, U> g, T t) => g.M(t);
    static string CallN<T, U>(IH<T, U> g, U u) => g.N(u);
    static void Main()
    {
        Console.WriteLine(((I)new D1()).M(1));
        Console.WriteLine(((I)new D2()).M(1));
        IG<int> c3 = new C3(); Console.WriteLine(GM(c3, 1) + " " + c3.N(1));
        var c4 = new C4(); Console.WriteLine(CallM(c4, 1) + " " + CallN(c4, 1));
    }
    static string GM<T>(IG<T> g, T t) => g.M(t);
}
