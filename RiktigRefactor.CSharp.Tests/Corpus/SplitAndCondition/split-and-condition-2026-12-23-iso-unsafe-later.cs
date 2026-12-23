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
        var arr = new int[1];
        /*@a*/if (T("a") && F(out var x))
        {
            Console.WriteLine("body " + x);
        }
        unsafe { x = 3; fixed (int* p = &arr[0]) { } }
        Show();
    }
}
