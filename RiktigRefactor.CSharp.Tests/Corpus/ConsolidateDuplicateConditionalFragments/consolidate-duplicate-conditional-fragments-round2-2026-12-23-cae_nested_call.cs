// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static string Id(object? v, [CallerArgumentExpression("v")] string? e = null) => e + ":" + v;
    static void Check(object? v, [CallerArgumentExpression("v")] string? e = null) => Console.WriteLine(e + "=" + v);
    static void Run(bool c)
    {
        int x = 1;
        /*@a*/if (c)
        {
            x++;
            Console.WriteLine(Id(x+1));
        }
        else
        {
            x--;
            Console.WriteLine(Id(x + 1));
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
