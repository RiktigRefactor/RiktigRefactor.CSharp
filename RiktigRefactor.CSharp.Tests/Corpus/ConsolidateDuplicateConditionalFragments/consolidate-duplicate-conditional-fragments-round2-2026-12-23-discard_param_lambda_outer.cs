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
        Func<int, int> h = _ =>
        {
            int r = 0;
            /*@a*/if (c)
            {
                r = 1;
                _ = r + 1;
            }
            else
            {
                r = 2;
                _ = r + 1;
            }
            return _;
        };
        Console.WriteLine(h(10));
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
