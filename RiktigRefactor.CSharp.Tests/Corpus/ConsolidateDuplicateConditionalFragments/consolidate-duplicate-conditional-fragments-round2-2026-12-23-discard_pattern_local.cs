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
        object o = 3;
        Func<object> g;
        /*@a*/if (c)
        {
            int _ = 2;
            g = () => _;
            Console.WriteLine(o is int _);
        }
        else
        {
            g = () => 0;
            Console.WriteLine(o is int _);
        }
        Console.WriteLine(g());
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
