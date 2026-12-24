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
            n++;
            x = n;
        }
        else
        {
            n--;
            x = n;
        }
        
        Console.WriteLine(x);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
