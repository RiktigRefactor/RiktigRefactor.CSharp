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
        /*@a*/if (int.TryParse(c ? "5" : "z", out var x))
        {
            Console.WriteLine("a");
            Console.WriteLine(x);
        }
        else
        {
            Console.WriteLine("b");
            Console.WriteLine(x);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
