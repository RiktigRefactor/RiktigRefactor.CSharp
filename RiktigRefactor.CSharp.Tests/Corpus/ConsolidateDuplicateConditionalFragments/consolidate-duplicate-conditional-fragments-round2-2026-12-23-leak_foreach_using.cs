// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
class P
{
    static int k = 7;
    static int[] A(out int q) { q = 3; return new[] { 1 }; }
    static void Run(bool c)
    {
        int n = 0;
        /*@a*/if (c)
        {
            n++;
            foreach (var e in A(out var k)) { n += e + k; }
        }
        else
        {
            n--;
            foreach (var e in A(out var k)) { n += e + k; }
        }
        Console.WriteLine(k + " " + n);
    }
    static void Main()
    {
        Run(true); Run(false);
    }
}
