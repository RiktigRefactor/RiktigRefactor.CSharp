// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static int n = 100, m = 200;
    static object G(out int v) { v = 7; return new object(); }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        /*@a*/if (c)
        {
            T("t");
            lock (G(out var n)) { T(n); }
        }
        else
        {
            T("f");
            lock (G(out var n)) { T(n); }
        }
        T(n);
        /*@b*/if (c)
        {
            T("t");
            using (G(out var m) as IDisposable) { T(m); }
        }
        else
        {
            T("f");
            using (G(out var m) as IDisposable) { T(m); }
        }
        T(m);
    }
}
