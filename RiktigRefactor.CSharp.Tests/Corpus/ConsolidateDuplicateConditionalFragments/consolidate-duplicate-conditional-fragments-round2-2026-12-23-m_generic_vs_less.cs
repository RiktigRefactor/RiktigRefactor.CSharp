// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static int A<T>(int v) => v; class B { }
    static void Run(bool c)
    {
        int n = 0;
        
        /*@a*/if (c)
        {
            n += 0;
            Console.WriteLine(A<B>(7));
        }
        else
        {
            n--;
            Console.WriteLine(A<B>(7));
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
