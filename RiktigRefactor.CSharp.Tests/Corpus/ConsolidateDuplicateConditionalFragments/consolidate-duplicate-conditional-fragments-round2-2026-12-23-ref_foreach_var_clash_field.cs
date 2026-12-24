// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static int q = 1000;
    static void Run(bool c)
    {
        int n = 0;
        
        
        /*@a*/if (c)
        {
            n++;
            foreach (var q in new[] { 1, 2 }) n += q;
        }
        else
        {
            n--;
            foreach (var q in new[] { 1, 2 }) n += q;
        }
        
        Console.WriteLine(n + q);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
