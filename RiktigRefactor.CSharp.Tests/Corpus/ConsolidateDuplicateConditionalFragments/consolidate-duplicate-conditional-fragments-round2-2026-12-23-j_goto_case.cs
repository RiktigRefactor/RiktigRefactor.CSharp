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
        
        switch (1) { case 1:
        /*@a*/if (c)
        {
            n++;
            goto case 2;
        }
        else
        {
            n--;
            goto case 2;
        }
        case 2: Console.WriteLine("two"); break; }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
