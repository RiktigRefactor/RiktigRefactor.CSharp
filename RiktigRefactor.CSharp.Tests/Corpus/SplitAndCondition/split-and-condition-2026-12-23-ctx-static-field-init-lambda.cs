// ATTACK a -
// ATTACK b -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
static class FI { public static bool p, q; public static Action f = () => { /*@a*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); }; public static event Action E = () => { /*@b*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); }; public static void Raise() => E(); }
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            FI.p = p; FI.q = q; FI.f(); FI.Raise();
        }
    }
}
