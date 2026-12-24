// ATTACK a -
using System;
using t = System.Int32;
class P
{
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        /*@a*/if (A() && o is t t) Console.WriteLine(t);
        Console.WriteLine(default(t));
    }
}
