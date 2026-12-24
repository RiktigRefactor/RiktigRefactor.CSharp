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
        int a = 1, b = 2;
        
        /*@a*/if (c)
        {
            a = 9;
            (a, b) = (b, a);
        }
        else
        {
            n--;
            (a, b) = (b, a);
        }
        
        Console.WriteLine(a + " " + b);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
