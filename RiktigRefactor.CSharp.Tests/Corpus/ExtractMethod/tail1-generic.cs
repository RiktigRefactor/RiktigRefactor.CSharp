// ATTACK a Extracted9
// ATTACK b Extracted9
// ATTACK c Extracted9
// ATTACK d Extracted9
// ATTACK e Extracted9
// ATTACK f Extracted9
// ATTACK g Extracted9
// ATTACK h Extracted9
// ATTACK i Extracted9
using System;
using System.Collections.Generic;
class Box<T>
{
    public class Inner { public T? V; }
    public static Inner Wrap(T v) { /*[a*/if (v is null) return new(); return new() { V = v };/*]a*/ }
    public static Box<U>.Inner Other<U>(U v) { /*[b*/if (v is null) return new(); return new() { V = v };/*]b*/ }
    public static K Pick<K, V>(Dictionary<K, V> d, bool b) where K : notnull where V : struct { /*[c*/foreach (var k in d.Keys) if (b) return k; throw new Exception("none");/*]c*/ }
    public static R Conv<S, R>(S s) where S : R { /*[d*/if (s is null) throw new Exception(); return s;/*]d*/ }
    public static Func<X> Lazy<X>() where X : new() { /*[e*/if (typeof(X) == typeof(int)) return () => default!; return () => new X();/*]e*/ }
    public static string Local<Q>(Q q)
    {
        List<W> In<W>(W w) { /*[f*/if (w is null) return []; return [w];/*]f*/ }
        /*[g*/if (q is null) return ""; return typeof(Q) + "" + In(q).Count;/*]g*/
    }
    public static A[] Arr<A>(int n) { /*[h*/if (n == 0) return []; return new A[n];/*]h*/ }
    public static A? Nul<A>(int n) where A : struct { /*[i*/if (n == 0) return null; return default(A);/*]i*/ }
}
class P
{
    static void Main()
    {
        Console.WriteLine(Box<int>.Wrap(3).V + Box<int>.Other("s").V + Box<int>.Pick(new Dictionary<string, int> { ["k"] = 1 }, true));
        Console.WriteLine(Box<int>.Conv<string, object>("x").GetType() + "" + Box<int>.Lazy<int>()() + Box<int>.Lazy<P>()() + Box<int>.Local("z") + Box<int>.Arr<int>(2).Length + Box<int>.Nul<int>(0) + Box<int>.Nul<int>(1));
    }
}
