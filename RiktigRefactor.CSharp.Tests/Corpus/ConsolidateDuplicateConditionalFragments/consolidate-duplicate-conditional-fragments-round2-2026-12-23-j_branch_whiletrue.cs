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
            while (true) { if (++n > 3) return; }
            Console.WriteLine("S" + n);
        }
        else
        {
            n--;
            Console.WriteLine("S" + n);
        }
        
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
