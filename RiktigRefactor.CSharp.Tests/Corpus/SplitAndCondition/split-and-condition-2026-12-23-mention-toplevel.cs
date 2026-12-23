// ATTACK a -
using System;
/*@a*/if (S.T("a") && S.F(out var x))
    Console.WriteLine("body " + x);
x = 3;
Console.WriteLine(x);
Console.WriteLine(S.x);
static class S
{
    public static int x = 100;
    public static bool T(string s) { Console.WriteLine(s); return true; }
    public static bool F(out int v) { v = 7; return true; }
}
