// ATTACK a -
using System;
class P
{
    static object o = (Func<int>)(() => 1);
    static bool A() => true;
    static int t() => 2;
    static void Main()
    {
        /*@a*/if (A() && o is Func<int> t) Console.WriteLine(t());
        t = () => 3;
        Console.WriteLine(t());
    }
}
