// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static IEnumerable<int> It(bool c)
    {
        int n = 0;
        
        try {
        /*@a*/if (c)
        {
            n++;
            yield return F(n);
        }
        else
        {
            n--;
            yield return F(n);
        }
        } finally { Console.WriteLine("fin"); }
        yield return 99;
    }
    static void Main()
    {
        foreach (var v in It(true)) { Console.WriteLine(v); break; } foreach (var v in It(false)) Console.WriteLine(v);
    }
}
