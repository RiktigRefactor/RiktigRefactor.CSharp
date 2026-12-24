// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int k = 7;
    static object L(out int q) { q = 3; return new object(); }
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            lock (L(out var k)) { Console.WriteLine(k); }
        }
        else
        {
            n--;
            lock (L(out var k)) { Console.WriteLine(k); }
        }
        Console.WriteLine(k + " " + n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
