// ATTACK a -
using System;
using System.Runtime.CompilerServices;
class P
{
    static int x = 100;
    static void Show() { Console.WriteLine(x); }
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static void Chk(Action v, [CallerArgumentExpression("v")] string? e = null) { Console.WriteLine(e!.Length); v(); }
    static void Main()
    {

        /*@a*/if (T("a") && F(out var x))
        {
            Console.WriteLine("body");
        }
#pragma warning disable CS0168
        Console.WriteLine("y");
        Show();
    }
}
