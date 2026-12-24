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
        dynamic d = "abc";
        /*@a*/if (c)
        {
            d = new int[2];
            Console.WriteLine(d.Length);
        }
        else
        {
            n--;
            Console.WriteLine(d.Length);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
