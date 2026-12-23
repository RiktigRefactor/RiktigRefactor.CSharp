// ATTACK a -
using System;
class P
{
    static int x = 100;
    static void Show() { Console.WriteLine(x); }
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static void G(out int v) { v = 55; }
    static void Main()
    {
        
        L1: L2: /*@a*/if (T("a") && F(out var x))
        {
            Console.WriteLine("body " + x);
        }
        x = 3;
        Show();
    }
}
