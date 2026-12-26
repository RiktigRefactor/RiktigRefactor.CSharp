// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MyInt = System.Int32;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    struct Money { public int V; public static implicit operator Money(int v) { L("convert " + v); return new Money { V = v }; } }
    static int Say(int v) { L("say " + v); return v; }
    static int Pay(Money price, long count, double rate)
    {
        var total = price.V * count;
        return (int)(total * rate);
    }
    static int Named(int first, int second)
    {
        var diff = first - second;
        return diff;
    }
    static int Unused(int used, int ignored)
    {
        var r = used + 1;
        return r;
    }
    static int Fn(Func<int, int> f, int seed)
    {
        var once = f(seed);
        return f(once);
    }
    static int Deflt(List<int>? items, int? n, (int x, int y) point)
    {
        var c = items?.Count ?? -1;
        return c + (n ?? 0) + point.x;
    }
    static string Obj(object o, string s)
    {
        var t = o.GetType().Name;
        return t + s;
    }
    static int Twice(int value)
    {
        var doubled = value * 2;
        return doubled;
    }
    static void Main()
    {
        var a = /*@a*/Pay(Say(3), Say(2), 1.5f);
        L(a);
        var b = /*@b*/Named(second: Say(1), first: Say(2));
        L(b);
        var c = /*@c*/Unused(Say(1), Say(2));
        L(c);
        var d = /*@d*/Fn(x => x * 3, Say(2));
        L(d);
        var e = /*@e*/Deflt(null, default, (1, 2));
        L(e);
        var f = /*@f*/Deflt(new(), 4, default);
        L(f);
        var g = /*@g*/Obj(5, "x" + Say(1));
        L(g);
        var i = 0;
        var h = /*@h*/Named(i++, i++);
        L(h);
        {
            var value = 4;
            var doubled = 1;
            L(value + doubled);
        }
        var z = /*@i*/Twice(Say(7));
        L(z);
    }
}
