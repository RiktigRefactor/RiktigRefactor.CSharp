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
static class EX
{
    extension(int n)
    {
        public bool Both(bool p, bool q) { /*@a*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); return p; }
        public bool Prop { get { bool p = n > 0, q = n > 1; /*@b*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); return p; } }
    }
    extension(int)
    {
        public static bool St(bool p, bool q) { /*@c*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); return p; }
    }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            m.Both(p, q); _ = m.Prop; int.St(p, q);
        }
    }
}
