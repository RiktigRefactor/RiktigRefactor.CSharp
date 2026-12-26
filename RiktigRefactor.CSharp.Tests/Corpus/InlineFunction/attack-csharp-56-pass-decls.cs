// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    class R : IDisposable { public void Dispose() => L("closed"); }
    static int TupParam((int x, int y) p) => p.x + p.y;
    static int TupLocal(int v)
    {
        (int lo, int hi) t = (v, v + 1);
        return t.lo + t.hi;
    }
    static int TupLit(int v)
    {
        var t = (lo: v, hi: v + 1);
        return t.lo * t.hi;
    }
    static int Decon(int v)
    {
        var (q, r) = (v / 2, v % 2);
        return q + r;
    }
    static int Anon(int v)
    {
        var o = new { Half = v / 2, Rest = v % 2 };
        return o.Half + o.Rest;
    }
    static int Catch(int v)
    {
        var r = 0;
        try { r = 10 / v; }
        catch (DivideByZeroException ex) when (ex.Message.Length > 0) { r = -1; }
        finally { L("fin"); }
        return r;
    }
    static int Pattern(object o)
    {
        var n = 0;
        if (o is int i && i > 0) n = i;
        else if (o is string { Length: var len }) n = len;
        switch (o) { case long big: n = (int)big; break; }
        return n;
    }
    static int Const(int v)
    {
        const int K = 3;
        var scaled = v * K;
        return scaled;
    }
    static int Using(int v)
    {
        using (var res = new R())
        {
            L("using " + v);
        }
        return v;
    }
    static int Loops(int v)
    {
        var s = 0;
        for (var i = 0; i < v; i++) { if (i == 1) continue; s += i; }
        foreach (var e in new[] { 1, 2 }) { if (e > 1) break; s += e; }
        do { s++; } while (s < 3);
        return s;
    }
    static int Out(string text)
    {
        var ok = int.TryParse(text, out var parsed);
        return ok ? parsed : -1;
    }
    static int Disc(int v)
    {
        _ = v + 1;
        var (_, second) = (v, v * 2);
        return second;
    }
    static int Lock(int v)
    {
        lock (typeof(P)) { v += 1; }
        return v;
    }
    static int Throwing(int v)
    {
        if (v < 0) throw new ArgumentException("neg");
        return v;
    }
    static void Main()
    {
        {
            var a = /*@a*/TupParam((1, 2));
            L(a);
        }
        {
            var a = /*@b*/TupLocal(3);
            L(a);
        }
        {
            var a = /*@c*/TupLit(3);
            L(a);
        }
        {
            var a = /*@d*/Decon(7);
            L(a);
        }
        {
            var a = /*@e*/Anon(7);
            L(a);
        }
        {
            var a = /*@f*/Catch(0);
            L(a);
        }
        {
            var a = /*@g*/Pattern("abc");
            L(a);
        }
        {
            var a = /*@h*/Const(4);
            L(a);
        }
        {
            var a = /*@i*/Using(4);
            L(a);
        }
        {
            var a = /*@j*/Loops(4);
            L(a);
        }
        {
            var a = /*@k*/Out("12");
            L(a);
        }
        {
            var a = /*@l*/Disc(5);
            L(a);
        }
        {
            var a = /*@m*/Lock(5);
            L(a);
        }
        try {
            var a = /*@n*/Throwing(-5);
            L(a);
        } catch (Exception e) { L(e.Message); }
    }
}
