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
        (\u0074, var z) = (1, 2); Console.WriteLine(z);
        Console.WriteLine(P.t);
    }
}
