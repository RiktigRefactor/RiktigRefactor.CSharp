// ATTACK a -
using System;
class P
{
    static int x { get { Console.WriteLine("get"); return 1; } set { Console.WriteLine("set " + value); } }
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static void Main()
    {
        /*@a*/if (T("a") && F(out var x))
            Console.WriteLine("body " + x);
        x = 3;
        Console.WriteLine(x);
    }
}
