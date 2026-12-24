// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        if (o is string) Console.WriteLine("s");
        else /*@a*/if (A() && o is int t) Console.WriteLine(t);
        t = 9;
        Console.WriteLine(P.t);
    }
}
