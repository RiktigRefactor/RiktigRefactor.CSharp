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
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            (n +
                1).Dump();
        }
        else
        {
            n--;
            (n +
                1).Dump();
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
static class X { public static void Dump(this int v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine(e); } }
