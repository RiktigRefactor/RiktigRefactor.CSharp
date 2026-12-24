// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Collections.Generic;
class P
{
    static int x = 10, n = 20, v = 30;
    static void T(object s) => Console.WriteLine(s);
    static void A(object o)
    {
        if (o is not int x)
        {
            T("no");
            return;
        }
        else
        {
            T("int");
        }
        /*@a*/T(x);
    }
    static void B(object o)
    {
        if (o is string)
        {
            T("s");
        }
        else if (o is int n && n > 0)
        {
            T(n);
        }
        else
        {
            T("no");
        }
        /*@b*/n++;
        T(P.n);
    }
    static void C(object o, Dictionary<string, int> d)
    {
        if (!d.TryGetValue("k", out var v))
        {
            T("none");
        }
        else
        {
            T(v);
        }
        /*@c*/T(v);
    }
    static void D(object o)
    {
        if (o is string)
        {
            _ = o is string { Length: var x };
            T("s");
        }
        else
        {
            foreach (var x in new[] { 1 }) { }
            T("no");
        }
        /*@d*/T(x);
    }
    static void E(object o)
    {
        if (o is string)
        {
            T("s");
        }
        else
        {
            switch (o) { case int x: T(x); break; }
            { int n = 1; T(n); }
            for (int v = 0; v < 1; v++) { }
        }
        /*@e*/T(x + n + v);
    }
    static void F(object o)
    {
        if (o is string)
        {
            T("s");
        }
        else
        {
            const int Red = 5;
            T(Red);
        }
        /*@f*/T(o is Red ? "is" : "not");
    }
    static void Main()
    {
        var d = new Dictionary<string, int> { ["k"] = 7 };
        foreach (var o in new object[] { "s", 5, -1, 2.0, new Red() }) { A(o); B(o); C(o, d); D(o); E(o); F(o); }
    }
}
class Red { }
