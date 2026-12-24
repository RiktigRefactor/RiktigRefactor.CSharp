// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        for (int i = 0; i < 2; i++, t += 1)
            /*@a*/if (A() && o is int t) Console.WriteLine(t);
        Console.WriteLine(P.t);
    }
}
