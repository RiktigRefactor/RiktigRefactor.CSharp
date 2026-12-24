// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int _;
    static void Run(bool c)
    {
        int x = 1;
        /*@a*/if (c)
        {
            x++;
            _ = x;
        }
        else
        {
            x--;
            @_ = x;
        }
        Console.WriteLine(x);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
