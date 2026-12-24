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
        Span<int> sp = stackalloc int[2];
        
        /*@a*/if (c)
        {
            sp = sp.Slice(1);
            sp[0] += F(1);
        }
        else
        {
            sp[0] = 5;
            sp[0] += F(1);
        }
        
        Console.WriteLine(sp[0]);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
