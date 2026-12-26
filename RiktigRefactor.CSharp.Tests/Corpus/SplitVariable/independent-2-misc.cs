// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK d second
// ATTACK e second
// ATTACK f second
// ATTACK g second
// ATTACK h second
using System;
using System.Linq;
using System.Runtime.CompilerServices;
ref struct Holder { public ref int R; public void Set(ref int v) { } }
struct T2 { public int A; public (int P, int Q) N; }
class P
{
    static unsafe int* keep;
    static unsafe void Stash(ref int v) { keep = (int*)Unsafe.AsPointer(ref v); }
    static void A()
    {
        int x = 1;
        var q = from a in new[] { 1, 2, 3 } where a > x select a;
        /*@a*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(q.Count());
    }
    static void B()
    {
        int x = 1;
        TypedReference tr = __makeref(x);
        /*@b*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(__refvalue(tr, int));
    }
    static unsafe void C()
    {
        int x = 1;
        Stash(ref x);
        /*@c*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(*keep);
    }
    static void D()
    {
        T2 x = default;
        Console.WriteLine(x.A);
        /*@d*/x = new T2 { A = 2 };
        x.N.P = 5;
        Console.WriteLine(x.N.P + x.A);
        x = new T2 { A = 3 };
        Console.WriteLine(x.N.P + x.A);
    }
    static void E(int x)
    {
        Console.WriteLine(x);
        /*@e*/x = 2;
        Console.WriteLine(x);
    }
    static void F()
    {
        string? s = null;
        Console.WriteLine(s is null);
        /*@f*/s = "abc";
        Console.WriteLine(s.Length);
    }
    static void G()
    {
        var s = "a";
        Console.WriteLine(s);
        /*@g*/s = null;
        Console.WriteLine(s is null);
    }
    static void H()
    {
        object o = 1;
        Console.WriteLine(o);
        /*@h*/o = "str";
        if (o is string t) Console.WriteLine(t.Length);
        switch (o) { case string u when u.Length > 1: Console.WriteLine(u); break; }
    }
    static void Main() { A(); B(); C(); D(); E(1); F(); G(); H(); }
}
