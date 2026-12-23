// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
struct SA { public int A, B; public SA(bool p, bool q) { /*@a*/if (H.T("a", p) && H.T("b", q)) { A = 1; } B = 2; } }
static class DA
{
    static bool F(out int v) { v = 7; return true; }
    public static void Run(bool p, bool q, int m, object o)
    {
        int y;
        /*@b*/if (o is var _ && F(out y)) { Console.WriteLine(y); }
        /*@c*/if (!(H.T("c", p) && F(out y)) && q) { return; }
        int z;
        /*@d*/if (F(out z) && z > m) z++;
        Console.WriteLine(z);
        int w;
        while (true) { /*@e*/if (H.T("e", p) && F(out w)) break; w = 1; break; }
        Console.WriteLine(w);
        var sa = new SA(p, q); Console.WriteLine(sa.A + sa.B);
    }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            DA.Run(p, q, m, m);
        }
    }
}
