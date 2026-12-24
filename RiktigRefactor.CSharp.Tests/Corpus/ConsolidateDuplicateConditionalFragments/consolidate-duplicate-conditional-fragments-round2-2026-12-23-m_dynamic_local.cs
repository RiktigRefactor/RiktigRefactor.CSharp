// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Sh(int v) => Console.WriteLine("int");
    static void Sh(object v) => Console.WriteLine("obj");
    static object d = 5;
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            dynamic d = 1;
            Sh(d);
        }
        else
        {
            n--;
            Sh(d);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
