// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static T Sum<T>(T a, T b) where T : System.Numerics.INumber<T> => a + b;
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine(Sum<int>(n, 2));
        }
        else
        {
            n--;
            Console.WriteLine(Sum<int>(n, 2));
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
