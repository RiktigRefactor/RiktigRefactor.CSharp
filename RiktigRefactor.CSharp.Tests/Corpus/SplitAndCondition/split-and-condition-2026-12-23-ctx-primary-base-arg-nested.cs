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
class BB { public BB(Func<Action> a) { a()(); } public BB(int z, Action a) { a(); } }
class DD(bool p, bool q) : BB(() => () => { /*@a*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); });
class EE(bool p, bool q) : BB(1, delegate { /*@b*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); });
class FF(bool p, bool q) : BB(() => { void L() { /*@c*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); } return L; });
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            new DD(p, q); new EE(p, q); new FF(p, q);
        }
    }
}
