// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int x = 100;
    static void Run(bool c)
    {
        object o = 5;
        /*@a*/if (c)
        {
            Console.WriteLine("a");
            Console.WriteLine(x);
        }
        else if (o is int x)
        {
            Console.WriteLine("b");
            Console.WriteLine(x);
        }
        else
        {
            x = 1;
            Console.WriteLine(x);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
