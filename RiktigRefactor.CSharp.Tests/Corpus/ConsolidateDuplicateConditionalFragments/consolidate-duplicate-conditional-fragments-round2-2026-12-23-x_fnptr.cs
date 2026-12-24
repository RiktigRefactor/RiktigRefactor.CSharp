// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static unsafe void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine(((delegate*<int, int>)&F)(n));
        }
        else
        {
            n--;
            Console.WriteLine(((delegate*<int, int>)&F)(n));
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
