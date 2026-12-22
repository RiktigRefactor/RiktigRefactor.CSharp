// ATTACK a q
// ATTACK b w
// ATTACK c k
// ATTACK d j
using System;
using System.Collections.Generic;
static class Ops
{
    public static IEnumerable<R> Select<T, R>(this IEnumerable<T> s, Func<T, R> f) { foreach (var x in s) { var r = f(x); Console.WriteLine("select " + r); yield return r; } }
    public static IEnumerable<T> Where<T>(this IEnumerable<T> s, Func<T, bool> f) { foreach (var x in s) { Console.WriteLine("where " + x); if (f(x)) yield return x; } }
    public static IEnumerable<R> SelectMany<T, C, R>(this IEnumerable<T> s, Func<T, IEnumerable<C>> f, Func<T, C, R> g) { foreach (var x in s) foreach (var c in f(x)) yield return g(x, c); }
}
class P
{
    static void Main()
    {
        var xs = new[] { 1, 2 };
        foreach (var r in from /*@a*/x in xs let /*@b*/y = x * 2 where y > 2 select x + y) Console.WriteLine(r);
        foreach (var r in from /*@c*/i in xs from /*@d*/n in xs where i < n select i * n) Console.WriteLine(r);
    }
}
