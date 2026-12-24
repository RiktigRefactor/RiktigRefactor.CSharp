// ATTACK a -
using System;
class P
{
    static int t = 7;
    static object o = 5;
    static bool A() => true;
    static void Main()
    {
        /*@a*/if (A() && o is int t) { Console.WriteLine(t); }
        unsafe { int* p = &\u0074; *p = 13; }
        Console.WriteLine(P.t);
    }
}
