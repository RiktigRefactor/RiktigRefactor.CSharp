// ATTACK a -
using System;
class P
{
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static void Main()
    {
        int x = 1;
        Action act = () =>
        {
            /*@a*/if (T("a") && F(out var x))
                Console.WriteLine("body " + x);
            x = 10;
            Console.WriteLine(x);
        };
        act();
        Console.WriteLine(x);
    }
}
