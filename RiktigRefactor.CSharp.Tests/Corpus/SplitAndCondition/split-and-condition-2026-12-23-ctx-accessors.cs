// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
class AC
{
    bool p, q; int v;
    public AC(bool p, bool q) { this.p = p; this.q = q; /*@a*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); }
    static AC() { bool p = true, q = Environment.ProcessorCount > 0; /*@b*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); }
    public int V { get { /*@c*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); return v; } set { /*@d*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); v = value; } }
    public int W { get; init { /*@e*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); field = value; } }
    public int this[int i] { get { /*@f*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); return i; } }
    public event Action Ev { add { /*@g*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); } remove { /*@h*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); } }
    public static bool operator !(AC c) { bool p = c.p, q = c.q; /*@i*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); return p; }
    public static explicit operator int(AC c) { bool p = c.p, q = c.q; /*@j*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); return 1; }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            var c = new AC(p, q) { W = 1 }; c.V = c.V + c[1]; c.Ev += null!; c.Ev -= null!; _ = !c; _ = (int)c;
        }
    }
}
