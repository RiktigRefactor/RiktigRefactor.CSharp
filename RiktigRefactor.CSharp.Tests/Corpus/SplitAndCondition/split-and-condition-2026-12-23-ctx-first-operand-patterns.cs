// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
static class FP
{
    static bool F(int n, out int v) { v = n; return n > 0; }
    public static void Run(object o, int m)
    {
        /*@a*/if (o is int i && i > 1) Console.WriteLine("a" + i);
        /*@b*/if (F(m, out var x) && x > 1 && F(x - 2, out var y)) Console.WriteLine("b" + y);
        /*@c*/if (o is int k && F(k, out _) && k is > 0 and var k2) Console.WriteLine("c" + k2);
        /*@d*/if (!(o is not int j) && j > 2) Console.WriteLine("d" + j);
        if (o is int n1 && n1 > 0) Console.WriteLine(n1);
        else /*@e*/if (o is int n2 && n2 == 0) Console.WriteLine("zero" + n2);
        i = 9; Console.WriteLine(i);
    }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            FP.Run(m, m);
        }
    }
}
