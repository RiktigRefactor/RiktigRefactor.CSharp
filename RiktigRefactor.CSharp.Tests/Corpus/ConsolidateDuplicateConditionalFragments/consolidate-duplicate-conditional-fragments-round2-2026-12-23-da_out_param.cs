// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{

    static void Run(bool c, out int r)
    {
        /*@a*/if (c)
        {
            Console.WriteLine("a");
            r = 1;
        }
        else
        {
            Console.WriteLine("b");
            r = 1;
        }
    }
    static void Main()
    {
        Run(true, out var a); Run(false, out var b); Console.WriteLine(a + b);
    }
}
