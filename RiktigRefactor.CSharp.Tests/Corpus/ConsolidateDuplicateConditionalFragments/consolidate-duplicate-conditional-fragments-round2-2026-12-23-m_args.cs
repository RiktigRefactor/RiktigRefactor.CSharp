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
        int field = 2;
        /*@a*/if (c)
        {
            field++;
            Console.WriteLine(field + nameof(field));
        }
        else
        {
            n--;
            Console.WriteLine(field + nameof(field));
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
