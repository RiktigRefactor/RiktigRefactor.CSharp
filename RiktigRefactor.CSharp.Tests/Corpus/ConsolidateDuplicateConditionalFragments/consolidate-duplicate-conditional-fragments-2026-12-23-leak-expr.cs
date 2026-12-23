// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static int n = 100, m = 200, p = 300, q = 400;
    static bool G(out int v) { v = 7; return true; }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        object o = 7;
        /*@a*/if (c)
        {
            T("t");
            G(out var n);
        }
        else
        {
            T("f");
            G(out var n);
        }
        T(n);
        /*@b*/if (c)
        {
            T("t");
            _ = o is int m;
        }
        else
        {
            T("f");
            _ = o is int m;
        }
        T(m);
        /*@d*/if (c)
        {
            T("t");
            var (p, q) = (1, 2);
        }
        else
        {
            T("f");
            var (p, q) = (1, 2);
        }
        T(p);
        /*@e*/if (c)
        {
            T("t");
            (int p, q) = (1, 2);
        }
        else
        {
            T("f");
            (int p, q) = (1, 2);
        }
        T(q);
        /*@f*/if (c)
        {
            T("t");
            G(out _);
        }
        else
        {
            T("f");
            G(out _);
        }
        /*@g*/if (c)
        {
            T("t");
            G(out int _);
        }
        else
        {
            T("f");
            G(out int _);
        }
        /*@h*/if (c)
        {
            T("t");
            T(o is int and > 3);
        }
        else
        {
            T("f");
            T(o is int and > 3);
        }
    }
}
