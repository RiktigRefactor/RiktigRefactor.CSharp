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

        try {
        /*@a*/if (c)
        {
            T("t");
            throw new Exception(G(out var n).ToString());
        }
        else
        {
            T("f");
            throw new Exception(G(out var n).ToString());
        }
        } catch (Exception e) { T(e.Message); }
        T(n);
    }
}
