// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
static class LK
{
    public static void Run(bool p, bool q)
    {
        void L1() { /*@a*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); }
        static void L2(bool p, bool q) { /*@b*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); }
        Action l3 = () => { /*@c*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); };
        Action<bool> l4 = static q => { bool p = q; /*@d*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); };
        Func<Task> l5 = async () => { await Task.Yield(); /*@e*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); };
        Action l6 = delegate { /*@f*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); };
        L1(); L2(p, q); l3(); l4(q); l5().GetAwaiter().GetResult(); l6();
        var qq = from z in new[] { 1 } let f = (Func<int>)(() => { /*@g*/if (H.T("a", p) && H.T("b", q)) return 1; return z; }) select f();
        Console.WriteLine(qq.First());
    }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            LK.Run(p, q);
        }
    }
}
