// ATTACK a -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static int n = 100;
    static int G(out int v) { v = 7; return 1; }
    static void Main()
    {
        foreach (var v in Run(true)) T(v); foreach (var v in Run(false)) T(v);
    }
    static IEnumerable<int> Run(bool c)
    {

        /*@a*/if (c)
        {
            T("t");
            yield return G(out var n);
        }
        else
        {
            T("f");
            yield return G(out var n);
        }
        T(n);
        yield return n;
    }
}
