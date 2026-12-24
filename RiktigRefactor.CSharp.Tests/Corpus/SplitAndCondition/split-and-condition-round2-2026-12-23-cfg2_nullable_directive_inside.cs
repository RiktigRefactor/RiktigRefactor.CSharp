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
        /*@a*/if (A() && B())
        {
#nullable disable
            string s = null;
#nullable restore
            S(s == null ? 1 : 2);
        }
        Console.WriteLine(P.t);
    }
}
