// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static int n = 100;
    static bool G(out int v) { v = 7; return true; }
    static int[] H(out int v) { v = 7; return new[] { 1 }; }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int k = 0;
        /*@a*/if (c)
        {
            T("t");
            while (G(out var n) && k++ < 1) T(n);
        }
        else
        {
            T("f");
            while (G(out var n) && k++ < 1) T(n);
        }
        T(n);
        /*@b*/if (c)
        {
            T("t");
            foreach (var q in H(out var n)) T(n + q);
        }
        else
        {
            T("f");
            foreach (var q in H(out var n)) T(n + q);
        }
        T(n);
        /*@d*/if (c)
        {
            T("t");
            for (var i = G(out var n) ? 0 : 1; i < 1; i++) T(n);
        }
        else
        {
            T("f");
            for (var i = G(out var n) ? 0 : 1; i < 1; i++) T(n);
        }
        T(n);
        /*@e*/if (c)
        {
            T("t");
            do { T("b"); } while (G(out var n) && n < 0);
        }
        else
        {
            T("f");
            do { T("b"); } while (G(out var n) && n < 0);
        }
        T(n);
    }
}
