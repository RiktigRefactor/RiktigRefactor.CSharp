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
        /*@a*/if (c)
        {
            n++;
            while (o is int k && n < 0) { n += k; }
        }
        else
        {
            n--;
            while (o is int k && n < 0) { n += k; }
        }
        Console.WriteLine(k + " " + n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
