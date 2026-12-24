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
            if (n > 0) { F(1); } else if (n < -5) { F(2); } else { F(3); }
        }
        else
        {
            n--;
            if (n > 0) { F(1); } else if (n < -5) { F(2); } else { F(3); }
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
