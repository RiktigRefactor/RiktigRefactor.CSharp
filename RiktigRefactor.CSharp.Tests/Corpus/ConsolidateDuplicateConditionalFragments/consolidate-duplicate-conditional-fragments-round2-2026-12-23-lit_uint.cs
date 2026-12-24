// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{

    static void Run(bool c)
    {
        int x = 1;
        /*@a*/if (c)
        {
            x++;
            Console.WriteLine((1u).GetType());
        }
        else
        {
            x--;
            Console.WriteLine((1U).GetType());
        }
        Console.WriteLine(x);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
