// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static string Chk(int v, [CallerArgumentExpression("v")] string e = "") => e;
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Console.WriteLine($"{Chk(n +
                1)}");
        }
        else
        {
            n--;
            Console.WriteLine($"{Chk(n +
                1)}");
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
