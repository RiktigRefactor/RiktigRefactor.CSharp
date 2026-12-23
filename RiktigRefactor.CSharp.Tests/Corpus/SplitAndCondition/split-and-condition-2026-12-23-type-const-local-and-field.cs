// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
class P
{
    const bool K = true;
    static readonly bool RO = true;
    static bool T(string s, bool r) { Console.WriteLine(s); return r; }
    static void Main()
    {
        const bool L = true;
        /*@a*/if (K && T("a", true)) Console.WriteLine("1");
        /*@b*/if (T("b", true) && L) Console.WriteLine("2");
        /*@c*/if (T("c", true) && RO) Console.WriteLine("3");
    }
}
