// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Run(bool c)
    {
        int n = 0;
        int m = 5; Func<int> g = () => m;
        
        /*@a*/if (c)
        {
            m = 7;
            n += F(g());
        }
        else
        {
            g = () => 1;
            n += F(g());
        }
        
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
