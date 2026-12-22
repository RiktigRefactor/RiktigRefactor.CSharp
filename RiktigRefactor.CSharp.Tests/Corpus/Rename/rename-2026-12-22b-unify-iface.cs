// ATTACK a M
// ATTACK b M
// ATTACK c M
// ATTACK d M
// ATTACK e M
// ATTACK f M
// ATTACK g M
// ATTACK h M
using System;
interface I { string M(int i); }
interface IG<T> { string M(T t); }
class B1<T> { public virtual string /*@a*/N(int i) => "B1.N(int)"; public virtual string M(T t) => "B1.M(T)"; }
class D1 : B1<int>, I { }
class B2<T> { public virtual string M(T t) => "B2.M(T)"; public virtual string /*@b*/N(int i) => "B2.N(int)"; }
class D2 : B2<int>, I { }
class B3<T> { public virtual string /*@c*/N(T t) => "B3.N(T)"; public virtual string M(int i) => "B3.M(int)"; }
class D3 : B3<int>, I { }
class B4<T> : IG<T> { public virtual string /*@d*/N(int i) => "B4.N(int)"; public virtual string M(T t) => "B4.M(T)"; }
class D4 : B4<int> { }
class B5<T> : IG<int> { public virtual string /*@e*/N(T t) => "B5.N(T)"; public virtual string M(int t) => "B5.M(int)"; }
class D5 : B5<int> { }
class B6<T, U> : IG<T> { public string /*@f*/N(U i) => "B6.N(U)"; public string M(T t) => "B6.M(T)"; }
class D6 : B6<int, int> { }
class B7<T, U> { public string /*@g*/N(U i) => "B7.N(U)"; public string M(T t) => "B7.M(T)"; }
class D7 : B7<int, int>, I { }
class B8<T, U> : IG<U> { public virtual string /*@h*/N(T i) => "B8.N(T)"; public virtual string M(U t) => "B8.M(U)"; }
class D8 : B8<int, int>, IG<int> { }
class P
{
    static void Main()
    {
        Console.WriteLine(((I)new D1()).M(1));
        Console.WriteLine(((I)new D2()).M(1));
        Console.WriteLine(((I)new D3()).M(1));
        Console.WriteLine(((IG<int>)new D4()).M(1));
        Console.WriteLine(((IG<int>)new D5()).M(1));
        Console.WriteLine(((IG<int>)new D6()).M(1));
        Console.WriteLine(((I)new D7()).M(1));
        Console.WriteLine(((IG<int>)new D8()).M(1));
    }
}
