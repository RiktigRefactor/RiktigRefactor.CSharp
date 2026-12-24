// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int k = 7;
    static void Run(bool c)
    {
        object o = 5;
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine(o is int k ? k : -1);
        }
        else
        {
            n--;
            Console.WriteLine(o is int k ? k : -1);
        }
        Console.WriteLine(n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
