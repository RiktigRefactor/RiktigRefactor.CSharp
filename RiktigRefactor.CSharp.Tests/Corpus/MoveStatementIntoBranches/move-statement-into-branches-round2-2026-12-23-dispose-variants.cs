// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
using System.Threading.Tasks;
class D : IDisposable, IAsyncDisposable
{
    string n; public D(string n) { this.n = n; }
    public void Dispose() => Console.WriteLine("dispose " + n);
    public ValueTask DisposeAsync() { Console.WriteLine("adispose " + n); return default; }
}
ref struct RS { public void Dispose() => Console.WriteLine("rs dispose"); }
class P
{
    static void T(object s) => Console.WriteLine(s);
    static async Task Run(bool c)
    {
        if (c)
        {
            await using var d = new D("a");
        }
        else
        {
            T("e");
        }
        /*@a*/T("A");
        if (c)
        {
            T("t");
        }
        else
        {
            using RS rs = new(), rs2 = new();
        }
        /*@b*/T("B");
        if (c)
        {
            { using var d = new D("c"); }
            using (var d2 = new D("c2")) { }
        }
        else
        {
            try { using var d = new D("c3"); } finally { T("fin"); }
        }
        /*@c*/T("C");
        for (int i = 0; i < 2; i++)
        {
            if (c)
            {
                using var d = new D("d");
                continue;
            }
            else
            {
                T("e");
            }
            /*@d*/T("D");
        }
        using var outer = new D("outer");
        if (c)
        {
            T("t");
        }
        else if (!c)
        {
            T("ei");
        }
        else
        {
            using D d = new D("f"), d2 = new D("f2");
        }
        /*@e*/T("E");
        if (c)
        {
            T("t");
        }
        else
        {
            switch (c) { case false: using (new D("g")) { } break; }
            await using (new D("g2")) { }
            foreach (var q in new[] { 1 }) { using var d = new D("g3"); }
        }
        /*@f*/T("F");
        if (c)
        {
            T("t");
        }
        else
        {
            L1: L2: using var d = new D("h");
            T("e");
        }
        /*@g*/T("G");
    }
    static async Task Main() { await Run(true); await Run(false); }
}
