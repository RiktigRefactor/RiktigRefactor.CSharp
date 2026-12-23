// ATTACK a -
using System;
using System.Collections.Generic;
class P
{
    static bool F(int n, out int v) { v = n; return true; }
    static IEnumerable<Func<int>> Run()
    {
        int n = 0;
    top:
        n++;
        /*@a*/if (n < 4 && F(n, out var x))
        {
            yield return () => x;
            goto top;
        }
    }
    static void Main()
    {
        var fs = new List<Func<int>>(Run());
        foreach (var f in fs) Console.WriteLine(f());
    }
}
