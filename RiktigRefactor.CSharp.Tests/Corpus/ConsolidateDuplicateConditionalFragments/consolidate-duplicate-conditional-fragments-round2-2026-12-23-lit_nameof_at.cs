// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static string nameof(object o) => "mine";
    static void Run(bool c)
    {
        int x = 1;
        /*@a*/if (c)
        {
            x++;
            Console.WriteLine(nameof(x));
        }
        else
        {
            x--;
            Console.WriteLine(@nameof(x));
        }
        Console.WriteLine(x);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
