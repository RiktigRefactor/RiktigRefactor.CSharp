// ATTACK a -
using System;
class P
{
    static int x = 100;
    static void Show() { Console.WriteLine(x); }
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static void Main()
    {
        int k = 0;
        switch (k)
        {
            case 0:
                /*@a*/if (T("a") && F(out var x))
                    Console.WriteLine("body " + x);
                goto case 1;
            case 1:
                x = 3;
                Show();
                break;
        }
    }
}
