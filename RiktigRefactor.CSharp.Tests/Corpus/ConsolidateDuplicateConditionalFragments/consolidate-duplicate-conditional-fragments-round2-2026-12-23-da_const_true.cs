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
        int x;
        
        /*@a*/if (c)
        {
            x = 1;
            Console.WriteLine(x);
        }
        else
        {
            x = 2;
            Console.WriteLine(x);
        }
        
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
