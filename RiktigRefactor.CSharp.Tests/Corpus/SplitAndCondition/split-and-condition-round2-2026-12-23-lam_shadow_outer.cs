// ATTACK a -
using System;
class P
{
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        int t = 100;
        Action f = () =>
        {
            /*@a*/if (A() && o is int t) Console.WriteLine(t);
            t = 5;
        };
        f();
        Console.WriteLine(t);
    }
}
