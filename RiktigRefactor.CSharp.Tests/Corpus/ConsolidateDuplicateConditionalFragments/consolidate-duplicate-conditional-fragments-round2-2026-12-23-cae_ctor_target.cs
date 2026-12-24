// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    class Ix { public Ix(int i, [CallerArgumentExpression("i")] string e = "") { Console.WriteLine(e); } }
    static void Take(Ix i) { }
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            Take(new(n +
                1));
        }
        else
        {
            n--;
            Take(new(n +
                1));
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
