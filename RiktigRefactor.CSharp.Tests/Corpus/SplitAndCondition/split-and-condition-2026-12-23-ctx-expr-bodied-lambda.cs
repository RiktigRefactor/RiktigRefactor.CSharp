// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
class EB { public Action M(bool p, bool q) => () => { /*@a*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); }; public Action this[bool p, bool q] => () => { /*@b*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); }; public static Action operator +(EB e, bool p) => () => { bool q = p; /*@c*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); }; }
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            new EB().M(p, q)(); new EB()[p, q](); (new EB() + p)();
        }
    }
}
