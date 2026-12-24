// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Sh(int v) => Console.WriteLine(v);
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            int v = 5; n += v;
            Sh(v: 1);
        }
        else
        {
            n--;
            Sh(v: 1);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
