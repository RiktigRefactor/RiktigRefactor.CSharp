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
        /*@a*/if (c)
        {
            checked
            {
                n++;
                n += 5;
            }
        }
        else
        {
            checked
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
