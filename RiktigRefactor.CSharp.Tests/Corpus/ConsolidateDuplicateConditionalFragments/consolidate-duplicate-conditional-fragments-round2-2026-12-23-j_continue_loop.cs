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
        
        for (int i = 0; i < 3; i++) { Console.WriteLine(i);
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
        Console.WriteLine("no"); }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
