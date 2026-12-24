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
        foreach (var b in new[] { true, false })
        {
            if (c)
            {
                Console.WriteLine("x");
            }
            else /*@a*/if (b)
            {
                Console.WriteLine("y");
                Console.WriteLine("S");
            }
            else
            {
                Console.WriteLine("z");
                Console.WriteLine("S");
            }
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
