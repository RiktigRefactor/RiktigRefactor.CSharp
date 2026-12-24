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
        int a = 1, b = 2; ref readonly int r = ref (c ? ref a : ref b);
        
        /*@a*/if (c)
        {
            a = 10;
            Console.WriteLine(r);
        }
        else
        {
            b = 20;
            Console.WriteLine(r);
        }
        
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
