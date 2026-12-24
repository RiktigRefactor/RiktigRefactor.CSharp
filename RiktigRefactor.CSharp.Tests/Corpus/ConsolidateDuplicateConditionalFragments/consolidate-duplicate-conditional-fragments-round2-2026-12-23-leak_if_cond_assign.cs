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
        object o = c ? 5 : "s";
        /*@a*/if (o is int x)
        {
            Console.WriteLine("a");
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
