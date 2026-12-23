// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static int n = 100;
    static bool G(out int v) { v = 7; return true; }
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        /*@a*/if (c)
        {
            T("t");
            if (G(out var n)) T(n);
        }
        else
        {
            T("f");
            if (G(out var n)) T(n);
        }
        T(n);
    }
}
