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
            Console.WriteLine("a"u8.Length);
        }
        else
        {
            x--;
            Console.WriteLine("ab"u8.Length);
        }
        Console.WriteLine(x);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
