// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    class D : IDisposable { string n; public D(string n) { this.n = n; } public void Dispose() => T("dispose " + n); }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        /*@a*/if (c)
        {
            using var d = new D("a");
            T("S");
        }
        else
        {
            T("f");
            T("S");
        }
        /*@b*/if (c)
        {
            T("t");
            T("S");
        }
        else
        {
            using D d = new D("b"), e = new D("b2");
            T("S");
        }
        /*@d*/if (c)
        {
            T("t");
            T("S");
        }
        else if (!c)
        {
            using var _ = new D("d");
            T("S");
        }
        else { T("S"); }
        /*@e*/if (c)
        {
            { using var d = new D("e"); T("in"); }
            T("S");
        }
        else
        {
            T("S");
        }
        /*@f*/if (c)
        {
            goto L;
            L: using var d = new D("f");
            T("S");
        }
        else
        {
            T("S");
        }
        /*@g*/if (c)
        {
            using (var d = new D("g")) { T("in"); }
            T("S");
        }
        else
        {
            T("S");
        }
    }
}
