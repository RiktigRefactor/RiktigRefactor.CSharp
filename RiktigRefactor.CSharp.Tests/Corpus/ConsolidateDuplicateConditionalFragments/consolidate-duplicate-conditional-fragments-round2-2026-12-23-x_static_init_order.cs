// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    class Late { public static int V = F(7); }
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            Console.WriteLine("before");
            Console.WriteLine(Late.V + n);
        }
        else
        {
            n--;
            Console.WriteLine(Late.V + n);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
