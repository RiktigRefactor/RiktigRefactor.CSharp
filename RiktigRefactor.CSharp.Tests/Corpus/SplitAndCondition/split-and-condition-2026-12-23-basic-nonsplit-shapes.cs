// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
class P
{
    static bool T(string s, bool r) { Console.WriteLine(s); return r; }
    static bool Both(bool x) => x;
    static void Main()
    {
        for (var m = 0; m < 8; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0, r = (m & 4) != 0;
            /*@a*/if (T("a", p) & T("b", q)) Console.WriteLine("a " + m);
            /*@b*/if (Both(T("a", p) && T("b", q))) Console.WriteLine("b " + m);
            /*@c*/if (T("a", p) && T("b", q) ? r : !r) Console.WriteLine("c " + m);
            /*@d*/if (!(T("a", p) && T("b", q))) Console.WriteLine("d " + m);
            /*@e*/if (T("a", p) && T("b", q) == r) Console.WriteLine("e " + m);
            /*@f*/if (T("a", p) && T("b", q) is true) Console.WriteLine("f " + m);
        }
    }
}
