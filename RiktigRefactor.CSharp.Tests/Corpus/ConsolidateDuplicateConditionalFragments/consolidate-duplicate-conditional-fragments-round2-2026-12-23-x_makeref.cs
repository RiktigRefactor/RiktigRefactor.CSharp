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
            Console.WriteLine(__refvalue(__makeref(n), int) + __reftype(__makeref(n)).Name);
        }
        else
        {
            n--;
            Console.WriteLine(__refvalue(__makeref(n), int) + __reftype(__makeref(n)).Name);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
