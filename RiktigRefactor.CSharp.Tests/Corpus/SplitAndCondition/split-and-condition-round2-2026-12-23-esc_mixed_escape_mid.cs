// ATTACK a -
using System;
class P
{
    static int t = 7; static int tt = 8;
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        /*@a*/if (A() && o is int tt) { Console.WriteLine(tt); }
        t\u0074 = 9; Console.WriteLine(tt);
        Console.WriteLine(P.tt);
    }
}
