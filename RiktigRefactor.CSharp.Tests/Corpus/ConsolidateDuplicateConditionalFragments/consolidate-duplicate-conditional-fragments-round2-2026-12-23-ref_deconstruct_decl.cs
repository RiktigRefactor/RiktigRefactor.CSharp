// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    record Pt(int X, int Y);
    static void Run(bool c)
    {
        int n = 0;
        var pt = new Pt(3, 4);
        
        /*@a*/if (c)
        {
            pt = new Pt(5, 6);
            var (a, b) = pt;
        }
        else
        {
            n--;
            var (a, b) = pt;
        }
        
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
