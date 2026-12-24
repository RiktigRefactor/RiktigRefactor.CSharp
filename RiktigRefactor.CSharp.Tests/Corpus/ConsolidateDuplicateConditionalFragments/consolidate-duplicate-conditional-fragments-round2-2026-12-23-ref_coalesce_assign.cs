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
        string? sv = null;
        
        /*@a*/if (c)
        {
            sv = "set";
            sv ??= F(n).ToString();
        }
        else
        {
            n--;
            sv ??= F(n).ToString();
        }
        
        Console.WriteLine(sv);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
