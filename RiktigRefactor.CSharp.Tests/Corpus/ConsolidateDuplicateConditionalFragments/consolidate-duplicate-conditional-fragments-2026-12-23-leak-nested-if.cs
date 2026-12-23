// ATTACK a -
// ATTACK b -
// ATTACK d -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static string n = "field";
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
            if (c) { T(1); } else if (o is int n) { T(n); }
        }
        else
        {
            T("f");
            if (c) { T(1); } else if (o is int n) { T(n); }
        }
        T(n);
        /*@b*/if (c)
        {
            T("t");
            if (c) T(1); else T(o is int n ? n : 0);
        }
        else
        {
            T("f");
            if (c) T(1); else T(o is int n ? n : 0);
        }
        T(n);
        /*@d*/if (c)
        {
            T("t");
            checked { T(o is int n ? n : 0); }
        }
        else
        {
            T("f");
            checked { T(o is int n ? n : 0); }
        }
        T(n);
    }
}
