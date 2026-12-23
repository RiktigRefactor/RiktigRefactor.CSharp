// ATTACK a -
using System;
using static S;
/*@a*/if (T("a") && F(out var x))
    Console.WriteLine("body " + x);
L();
Show();
void L() { x = 3; }
static class S
{
    public static int x = 100;
    public static void Show() { Console.WriteLine(S.x); }
    public static bool T(string s) { Console.WriteLine(s); return true; }
    public static bool F(out int v) { v = 7; return true; }
}
