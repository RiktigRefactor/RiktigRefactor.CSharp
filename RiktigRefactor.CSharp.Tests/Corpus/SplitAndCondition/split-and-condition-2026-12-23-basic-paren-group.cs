// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
class P
{
    static bool T(string s, bool r) { Console.WriteLine(s); return r; }
    static void Main()
    {
        for (var m = 0; m < 8; m++)
        {
            /*@a*/if ((T("a", (m & 1) != 0) && T("b", (m & 2) != 0)) && T("c", (m & 4) != 0))
                Console.WriteLine("body1 " + m);
            /*@b*/if (((T("a", (m & 1) != 0) && (T("b", (m & 2) != 0) && T("c", (m & 4) != 0)))))
                Console.WriteLine("body2 " + m);
            /*@c*/if (T("a", (m & 1) != 0) && T("b", (m & 2) != 0) || T("c", (m & 4) != 0))
                Console.WriteLine("body3 " + m);
        }
    }
}
