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
        int k = 0; Top: if (++k > 3) { Console.WriteLine(k); return; }
        
        /*@a*/if (c)
        {
            n++;
            goto Top;
        }
        else
        {
            n--;
            goto Top;
        }
        
        
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
