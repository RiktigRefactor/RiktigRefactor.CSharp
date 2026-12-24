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
        int n = int.MaxValue - 1;
        try {
        checked {
        /*@a*/if (c)
            unchecked
            {
                n++;
                n += 5;
            }
        else
            unchecked
            {
                n--;
                n += 5;
            }
        }
        } catch (OverflowException) { Console.WriteLine("ovf"); }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
