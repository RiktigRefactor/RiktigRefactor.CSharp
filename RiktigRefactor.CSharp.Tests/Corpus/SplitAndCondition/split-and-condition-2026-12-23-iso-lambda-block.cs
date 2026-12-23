// ATTACK a -
// ATTACK a2 -
using System;
class P
{
    static int x = 100;
    static void Show() { Console.WriteLine(x); }
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static Action act = () =>
    {
        /*@a*/if (T("a") && F(out var x))
            Console.WriteLine("body " + x);
        x = 3;
    };
    static int Prop
    {
        get
        {
            /*@a2*/if (T("a") && F(out var x))
                Console.WriteLine("body " + x);
            x = 4;
            return 1;
        }
    }
    static void Main() { act(); Show(); _ = Prop; Show(); }
}
