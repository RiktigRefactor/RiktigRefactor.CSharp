// ATTACK a -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
class BB { public BB(Action a) { a(); } }
class DD : BB { public DD(bool p, bool q) : base(() => { /*@a*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); }) { } }
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            new DD(p, q);
        }
    }
}
