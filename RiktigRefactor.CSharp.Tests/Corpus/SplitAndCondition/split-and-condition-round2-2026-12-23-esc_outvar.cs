// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        /*@a*/if (A() && int.TryParse("3", out var t)) { Console.WriteLine(t); }
        \u0074 = 9;
        Console.WriteLine(P.t);
    }
}
