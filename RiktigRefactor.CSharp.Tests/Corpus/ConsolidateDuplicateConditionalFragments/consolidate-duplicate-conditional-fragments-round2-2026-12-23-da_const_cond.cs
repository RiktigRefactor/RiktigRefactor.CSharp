// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    const bool K = true;
    static void Run(bool c)
    {
        int x;
        /*@a*/if (K)
        {
            x = 1;
            Console.WriteLine(x);
        }
        else
        {
            Console.WriteLine(x);
        }
        Console.WriteLine(x);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
