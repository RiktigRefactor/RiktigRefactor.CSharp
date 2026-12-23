// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
class BB(int z) { public int Z = z; }
class DD(bool p, bool q) : BB(p ? 1 : 2)
{
    public void M() { /*@a*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); }
    public Action A = () => { /*@b*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); };
}
class EE(bool p, bool q) : BB(((Func<int>)(() => 3))()) { public void M() { /*@c*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); } }
record RR(bool p, bool q) : RB(p) { public void M() { /*@d*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); } }
record RB(bool z);
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            new DD(p, q).M(); new DD(p, q).A(); new EE(p, q).M(); new RR(p, q).M();
        }
    }
}
