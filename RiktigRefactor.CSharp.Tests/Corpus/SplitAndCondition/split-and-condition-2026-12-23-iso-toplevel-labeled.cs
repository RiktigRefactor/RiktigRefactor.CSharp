// ATTACK a -
using System;
using static S;
int n = 0;
again:
/*@a*/if (T("a") && F(out var x))
    Console.WriteLine("body " + x);
x = 3;
Show();
if (n++ < 1) goto again;
static class S
{
    public static int x = 100;
    public static void Show() { Console.WriteLine(S.x); }
    public static bool T(string s) { Console.WriteLine(s); return true; }
    public static bool F(out int v) { v = 7; return true; }
}
