// ATTACK a -
using System;
class P
{
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static void M(int x)
    {
        void L()
        {
            /*@a*/if (T("a") && F(out var x))
                Console.WriteLine("body " + x);
            x = 10;
            Console.WriteLine(x);
        }
        L();
        Console.WriteLine(x);
    }
    static void Main() { M(1); }
}
