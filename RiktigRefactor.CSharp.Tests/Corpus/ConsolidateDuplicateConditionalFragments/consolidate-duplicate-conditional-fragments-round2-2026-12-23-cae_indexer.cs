// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    class Ix { public string this[int i, [CallerArgumentExpression("i")] string e = ""] => e; }
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine(new Ix()[n +
                1]);
        }
        else
        {
            n--;
            Console.WriteLine(new Ix()[n +
                1]);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
