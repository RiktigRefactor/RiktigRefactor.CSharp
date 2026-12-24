// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static void Chk(int v, [CallerArgumentExpression("v")] string e = "") => Console.WriteLine(e);
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            for (int i = 0; i < 1; i++)
            {
                Chk(n +
                    i);
            }
        }
        else
        {
            n--;
            for (int i = 0; i < 1; i++)
            {
                Chk(n +
                    i);
            }
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
