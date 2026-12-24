// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        /*@a*/if (A() && o is int \u0074) { Console.WriteLine(t); }
        t = 9;
        Console.WriteLine(t);
        Console.WriteLine(P.t);
    }
}
