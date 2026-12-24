// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Rd(in int x) { Console.WriteLine(x); }
    static void Rd(int x) { Console.WriteLine("val" + x); }
    static void Run(bool c)
    {
        int n = 0;
        
        
        /*@a*/if (c)
        {
            n++;
            Rd(in n);
        }
        else
        {
            n--;
            Rd(in n);
        }
        
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
