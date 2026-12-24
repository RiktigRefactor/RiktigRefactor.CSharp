// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        /*@a*/if (A() && o is int t) { Console.WriteLine(t); }
        foreach (var q in new[] { 1, 2 }) @t = q;
        Console.WriteLine(P.t);
    }
}
