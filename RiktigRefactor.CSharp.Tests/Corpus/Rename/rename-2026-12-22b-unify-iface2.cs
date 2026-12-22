// ATTACK a M
// ATTACK b M
// ATTACK c M
// ATTACK d M
// ATTACK e M
// ATTACK f M
// ATTACK g M
// ATTACK h M
// ATTACK i Q
using System;
interface I { string M(int i); }
interface IG<T> { string M(T t); }
class B1<T> { public string M(T t) => "B1.M(T)"; public string /*@a*/N(int i) => "B1.N(int)"; }
class D1 : B1<int>, I { }
class B2<T> { public virtual string M(T t) => "B2.M(T)"; }
class Mid2<T> : B2<T> { public virtual string /*@b*/N(int i) => "Mid2.N(int)"; }
class D2 : Mid2<int>, I { }
class B3<T> : IG<int> { public virtual string M(int t) => "B3.M(int)"; public virtual string /*@c*/N(T t) => "B3.N(T)"; }
class D3 : B3<int>, IG<int> { }
class B4<T, U> { public virtual string M(T t) => "B4.M(T)"; public virtual string /*@d*/N(U i) => "B4.N(U)"; }
class D4 : B4<int, int>, I { }
class B5<T> { public virtual string M(T t) => "B5.M(T)"; public virtual string /*@e*/N(int i) => "B5.N(int)"; }
class D5<V> : B5<V>, IG<V> { }
class B6<T> { public abstract class Inner : IG<T> { public abstract string M(T t); public virtual string /*@f*/N(int i) => "B6.N(int)"; } }
class D6 : B6<int>.Inner { public override string M(int t) => "D6.M"; }
class B7<T> { public virtual string M(T t) => "B7.M(T)"; public virtual string /*@g*/N(int i, int j = 0) => "B7.N(int,int)"; }
class D7 : B7<int>, I { }
class B8<T> { public virtual string M(T t) => "B8.M(T)"; public virtual string /*@h*/N(in int i) => "B8.N(in int)"; }
class D8 : B8<int>, I { }
class B9<T> { public virtual string /*@i*/M(T t) => "B9.M(T)"; public virtual string Q(int i) => "B9.Q(int)"; }
interface IQ { string Q(int i); }
class D9 : B9<int>, IQ { }
class P
{
    static void Main()
    {
        Console.WriteLine(((I)new D1()).M(1));
        Console.WriteLine(((I)new D2()).M(1));
        Console.WriteLine(((IG<int>)new D3()).M(1));
        Console.WriteLine(((I)new D4()).M(1));
        Console.WriteLine(((IG<int>)new D5<int>()).M(1));
        Console.WriteLine(((IG<int>)new D6()).M(1));
        Console.WriteLine(((I)new D7()).M(1));
        Console.WriteLine(((I)new D8()).M(1));
        Console.WriteLine(((IQ)new D9()).Q(1));
    }
}
