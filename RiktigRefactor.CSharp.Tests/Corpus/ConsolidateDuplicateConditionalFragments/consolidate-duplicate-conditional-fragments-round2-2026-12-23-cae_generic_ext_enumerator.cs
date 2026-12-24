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
            foreach (var q in n +
                1) Console.WriteLine(q);
        }
        else
        {
            n--;
            foreach (var q in n +
                1) Console.WriteLine(q);
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
static class X { public static IEnumerator<string> GetEnumerator(this int v, [CallerArgumentExpression("v")] string e = "") { yield return e; } }
