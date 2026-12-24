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
        
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine((nint)n + (nint)(nuint)3 + nint.Size * 0);
        }
        else
        {
            n--;
            Console.WriteLine((nint)n + (nint)(nuint)3 + nint.Size * 0);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
