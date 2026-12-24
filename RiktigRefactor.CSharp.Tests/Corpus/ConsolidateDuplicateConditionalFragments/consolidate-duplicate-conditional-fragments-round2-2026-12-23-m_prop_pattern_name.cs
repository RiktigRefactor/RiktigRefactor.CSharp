// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    class Bx { public int V; }
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            int V = 5; n += V;
            Console.WriteLine(new Bx() is { V: 0 });
        }
        else
        {
            n--;
            Console.WriteLine(new Bx() is { V: 0 });
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
