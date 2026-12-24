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
        int a = 0, b = 0; int* p = &a;
        
        /*@a*/if (c)
        {
            p = &a;
            *p += F(1);
        }
        else
        {
            p = &b;
            *p += F(1);
        }
        
        Console.WriteLine(a + " " + b);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
