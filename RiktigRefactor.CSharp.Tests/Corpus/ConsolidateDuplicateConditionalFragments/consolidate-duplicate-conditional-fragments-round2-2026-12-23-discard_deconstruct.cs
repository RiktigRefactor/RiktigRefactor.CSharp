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
        Func<object> g;
        int y;
        /*@a*/if (c)
        {
            int _ = 2;
            g = () => _;
            (_, y) = (7, 8);
        }
        else
        {
            g = () => 0;
            (_, y) = (7, 8);
        }
        Console.WriteLine(g() + " " + y);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
