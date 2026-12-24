// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static int G() => 100;
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            int G() => 1;
            Console.WriteLine(G());
        }
        else
        {
            n--;
            Console.WriteLine(G());
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
