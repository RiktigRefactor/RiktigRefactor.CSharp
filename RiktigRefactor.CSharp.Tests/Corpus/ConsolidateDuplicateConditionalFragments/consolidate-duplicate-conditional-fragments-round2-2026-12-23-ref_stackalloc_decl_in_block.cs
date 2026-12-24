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
            { Span<int> sp = stackalloc int[4]; sp[0] = n; n += sp[0]; }
        }
        else
        {
            n--;
            { Span<int> sp = stackalloc int[4]; sp[0] = n; n += sp[0]; }
        }
        
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
