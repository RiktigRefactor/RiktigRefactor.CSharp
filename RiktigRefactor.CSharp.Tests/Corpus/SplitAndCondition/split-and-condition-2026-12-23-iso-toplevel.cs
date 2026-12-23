// ATTACK a -
using System;
/*@a*/if (S.T("a") && S.F(out var x))
    Console.WriteLine("body " + x);
x = 3;
S.Show();
static class S
{
    static int x = 100;
    public static void Show() { Console.WriteLine(x); }
    public static bool T(string s) { Console.WriteLine(s); return true; }
    public static bool F(out int v) { v = 7; return true; }
}
