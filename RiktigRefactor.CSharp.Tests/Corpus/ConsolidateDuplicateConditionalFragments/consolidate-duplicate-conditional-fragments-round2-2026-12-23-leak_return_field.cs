// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int k = 7;
    static void Run(bool c)
    {
        object o = 5;
        int n = 0;
        goto S;
        E:
        Console.WriteLine(k + " " + n);
        return;
        S:
        /*@a*/if (c)
        {
            n++;
            if (o is int k && k > 100) return;
        }
        else
        {
            n--;
            if (o is int k && k > 100) return;
        }
        goto E;
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
