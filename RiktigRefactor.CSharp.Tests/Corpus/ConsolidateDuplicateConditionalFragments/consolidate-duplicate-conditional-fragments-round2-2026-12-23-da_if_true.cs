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
        int x;
        /*@a*/if (true)
        {
            x = 1;
            Console.WriteLine(x);
        }
        else
        {
            Console.WriteLine(x);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
