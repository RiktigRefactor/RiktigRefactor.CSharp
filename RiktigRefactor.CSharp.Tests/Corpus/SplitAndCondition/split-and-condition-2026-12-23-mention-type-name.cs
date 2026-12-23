// ATTACK a -
using System;
class Q { public const int Len = 1; public static string M() => "static"; }
class R { public int Len = 2; public string M() => "instance"; }
class P
{
    static bool T(string s) { Console.WriteLine(s); return true; }
    static void Main()
    {
        object o = new R();
        /*@a*/if (T("a") && o is R Q)
            Console.WriteLine("body " + Q.M());
        Console.WriteLine(nameof(Q.M));
        Q z = new Q();
        Console.WriteLine(z.GetType().Name);
    }
}
