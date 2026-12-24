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
        int x = 1;
        /*@a*/if (c)
        {
            x++;
            x = checked(x + int.MaxValue - 5);
        }
        else
        {
            x--;
            x = unchecked(x + int.MaxValue - 5);
        }
        Console.WriteLine(x);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
