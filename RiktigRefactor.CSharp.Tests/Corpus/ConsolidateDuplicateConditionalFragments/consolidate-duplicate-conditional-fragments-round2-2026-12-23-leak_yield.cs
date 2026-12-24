// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int k = 7;
    static IEnumerable<int> It(bool c)
    {
        object o = 5;
        /*@a*/if (c)
        {
            yield return 1;
            yield return o is int k ? k : 0;
        }
        else
        {
            yield return 2;
            yield return o is int k ? k : 0;
        }
        yield return 9;
    }
    static void Run(bool c)
    {
        foreach (var v in It(c)) Console.WriteLine(v);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
