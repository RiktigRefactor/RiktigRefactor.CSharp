// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static void Chk(int v, [CallerArgumentExpression("w")] string e = "none", int w = 0) => Console.WriteLine(e);
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Chk(n +
                1);
        }
        else
        {
            n--;
            Chk(n +
                1);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
