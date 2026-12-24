// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        /*@a*/if (A() && o is int @var) { Console.WriteLine(@var); }
        t = 1;
        Console.WriteLine(P.t);
    }
}
