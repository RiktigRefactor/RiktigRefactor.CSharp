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
        
        int i = 0; do { Console.WriteLine(i);
        /*@a*/if (c)
        {
            n++;
            continue;
        }
        else
        {
            n--;
            continue;
        }
        } while (++i < 3);
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
