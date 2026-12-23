// ATTACK a -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

class P
{
    static bool F(int n, out int v) { v = n; return true; }
    static bool G(Func<int> f) { return true; }
    static bool F2(int n, out int v, Func<int> f) { v = n; fsS.Add(f); return true; }
    static List<Func<int>> fsS = new();
    static bool Add(List<Func<int>> l, Func<int> f) { l.Add(f); return true; }
    static void Main()
    {

        var fs = new List<Func<int>>();
        int n = 0;
        
    top:
        n++;
        /*@a*/if (n < 4 && F(n, out var x))
        {
            switch (n) { case int k when G(() => x) && Add(fs, () => x): break; }
            goto top;
        }
        
        foreach (var f in fs) Console.WriteLine(f());

        foreach (var f in fsS) Console.WriteLine(f());
    }
}
