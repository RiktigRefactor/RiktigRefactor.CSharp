// ATTACK b -
// ATTACK d -
// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static string Mk(string s) { T("mk"); return s; }
    static void Two(bool c)
    {
        /*@b*/if (!c)
        {
            T("f");
            T("S");
        }
        else if (c)
        {
            T("t");
            A: using (new D("b0")) { }
            B: using var d = new D("b");
            T("S");
        }
        else
        {
            T("S");
        }
        /*@d*/if (c)
        {
            A:
            using var d = new D("d");
            T("S");
        }
        else
        {
            T("S");
        }
    }
    class D : IDisposable { string n; public D(string n) { this.n = n; } public void Dispose() => T("dispose " + n); }
    static void Main()
    {
        T(Run(true)); T(Run(false)); Two(true); Two(false);
    }
    static string Run(bool c)
    {

        /*@a*/if (c)
        {
            A: B: using var d = new D("a");
            return Mk("S");
        }
        else
        {
            return Mk("S");
        }
    }
}
