// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;

    static bool A() { Console.Write("A"); return true; }
    static bool B() { Console.Write("B"); return false; }
    static bool Pp() { Console.Write("p"); return true; }
    static void S(int k = 0) => Console.WriteLine("S" + k);
    static void T() => Console.WriteLine("T");
    static void Main()
    {
#pragma warning disable CS0162
        /*@a*/if (A() && B()) S();
#pragma warning restore CS0162
        Console.WriteLine(P.t);
    }
}
