// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static void Check(object? v, [CallerArgumentExpression("v")] string? e = null) => Console.WriteLine(e + "=" + v);
    static void Run(bool c)
    {
        int x = 1;
        /*@a*/if (c)
        {
            x++;
            Check('\x61');
        }
        else
        {
            x--;
            Check('a');
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
