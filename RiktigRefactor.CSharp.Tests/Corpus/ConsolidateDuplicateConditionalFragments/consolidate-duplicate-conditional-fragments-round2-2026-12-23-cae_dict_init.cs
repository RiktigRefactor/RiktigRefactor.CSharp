// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    class Ix { public int this[int i, [CallerArgumentExpression("i")] string e = ""] { set { Console.WriteLine(e); } } }
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            _ = new Ix { [n +
                1] = 3 };
        }
        else
        {
            n--;
            _ = new Ix { [n +
                1] = 3 };
        }
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
