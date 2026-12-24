// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Al(__arglist) { var it = new ArgIterator(__arglist); Console.WriteLine(it.GetRemainingCount()); }
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            n++;
            Al(__arglist(n, 1));
        }
        else
        {
            n--;
            Al(__arglist(n, 1));
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
