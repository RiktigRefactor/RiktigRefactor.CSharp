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
        \u0074 = 9;
        Console.WriteLine(\u0074);
        Console.WriteLine(P.t);
    }
}
