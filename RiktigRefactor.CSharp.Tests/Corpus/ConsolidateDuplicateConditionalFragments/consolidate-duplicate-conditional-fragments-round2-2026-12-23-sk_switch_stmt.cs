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
            switch (n)
            {
                case 1: F(1); break;
                default: F(0); break;
            }
        }
        else
        {
            n--;
            switch (n)
            {
                case 1: F(1); break;
                default: F(0); break;
            }
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
