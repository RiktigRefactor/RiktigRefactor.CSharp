// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{

    static void Run(bool c)
    {
        foreach (var k in new[] { 1, 2 })
        {
            switch (k)
            {
                case 1: /*@a*/if (c) { Console.WriteLine("a"); continue; } else { Console.WriteLine("b"); continue; }
                case 2: /*@b*/if (c) { Console.WriteLine("a"); Console.WriteLine("S"); } else { Console.WriteLine("b"); Console.WriteLine("S"); } break;
            }
            Console.WriteLine("after");
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
