// ATTACK a -
using System;
using static S;
static class S { public static int x = 1; }
class P
{
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static void Main()
    {
        /*@a*/if (T("a") && F(out var x))
            Console.WriteLine("body " + x);
        x = 10;
        Console.WriteLine(x);
        Console.WriteLine(S.x);
    }
}
