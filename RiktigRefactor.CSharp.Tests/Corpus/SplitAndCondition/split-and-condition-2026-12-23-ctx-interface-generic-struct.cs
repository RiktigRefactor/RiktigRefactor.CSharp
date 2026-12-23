// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
interface IDf { bool M(bool p, bool q) { /*@a*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); return p; } static virtual bool S(bool p, bool q) { /*@b*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); return q; } }
class Df : IDf { }
struct St<TT> where TT : struct { public TT v; public bool M(bool p, bool q) { /*@c*/if (H.T("a", p) && H.T("b", q) && H.T("c", v.Equals(default(TT)))) Console.WriteLine("s"); return p; } }
ref struct RS { public Span<int> sp; public bool M(bool p) { /*@d*/if (H.T("a", p) && sp[0] > 0 && sp.Length == 1) Console.WriteLine("s"); return p; } }
partial class PT { public partial bool M(bool p, bool q); }
partial class PT { public partial bool M(bool p, bool q) { /*@e*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); return p; } ~PT() { bool p = false, q = true; /*@f*/if (p && q) { } } }
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            ((IDf)new Df()).M(p, q); new St<int>().M(p, q); new RS { sp = stackalloc int[1] { m } }.M(p); new PT().M(p, q);
        }
    }
}
