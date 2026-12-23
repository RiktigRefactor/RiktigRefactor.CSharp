// ATTACK a -
using System;
using static S;
/*@a*/if (T("a") && F(out var x))
    Console.WriteLine("body " + x);
L();
Console.WriteLine(S.x);
void L() { x = 3; Console.WriteLine(x); }
static class S
{
    public static int x = 100;
    public static bool T(string s) { Console.WriteLine(s); return true; }
    public static bool F(out int v) { v = 7; return true; }
}
