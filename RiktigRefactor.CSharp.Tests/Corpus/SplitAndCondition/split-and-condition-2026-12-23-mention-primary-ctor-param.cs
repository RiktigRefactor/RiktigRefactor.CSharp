// ATTACK a -
using System;
class P(int x)
{
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    void M()
    {
        /*@a*/if (T("a") && F(out var x))
            Console.WriteLine("body " + x);
        x = 10;
        Console.WriteLine(x);
    }
    int Get() => x;
    static void Main() { var p = new P(1); p.M(); Console.WriteLine(p.Get()); }
}
