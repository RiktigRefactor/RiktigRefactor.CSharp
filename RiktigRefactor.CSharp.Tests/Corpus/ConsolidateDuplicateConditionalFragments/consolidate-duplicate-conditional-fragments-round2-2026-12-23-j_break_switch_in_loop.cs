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
        
        for (int i = 0; i < 3; i++) { switch (i) { case 1:
        /*@a*/if (c)
        {
            n++;
            break;
        }
        else
        {
            n--;
            break;
        }
        default: Console.WriteLine("d"); break; } }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
