// ATTACK a -
using System;
class P
{
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        int t = 100;
        void F()
        {
            /*@a*/if (A() && o is int t) Console.WriteLine(t);
            \u0074 = 5;
        }
        F();
        Console.WriteLine(t);
    }
}
