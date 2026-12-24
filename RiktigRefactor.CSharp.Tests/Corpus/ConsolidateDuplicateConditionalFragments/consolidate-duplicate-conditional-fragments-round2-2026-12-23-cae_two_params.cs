// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static void Chk(int a, int v, [CallerArgumentExpression("v")] string e = "", [CallerArgumentExpression("a")] string f = "") => Console.WriteLine(e + f);
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Chk(n, n *
                2);
        }
        else
        {
            n--;
            Chk(n, n *
                2);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
