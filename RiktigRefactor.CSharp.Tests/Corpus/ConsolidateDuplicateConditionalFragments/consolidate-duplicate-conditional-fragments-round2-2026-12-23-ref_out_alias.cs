// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Sw(ref int x, ref int y) { x++; y *= 2; }
    static void Run(bool c)
    {
        int n = 0;
        int a = 1;
        
        /*@a*/if (c)
        {
            a = 3;
            Sw(ref a, ref a);
        }
        else
        {
            a = 4;
            Sw(ref a, ref a);
        }
        
        Console.WriteLine(a);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
