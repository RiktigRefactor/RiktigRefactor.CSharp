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
static class EX
{
    extension(Action a)
    {
        public void Run2([System.Runtime.CompilerServices.CallerArgumentExpression(nameof(a))] string? e = null) { Console.WriteLine(e!.Length + ":" + e.Replace("\n", "|")); a(); }
    }
    extension(int n)
    {
        public int Sh([System.Runtime.CompilerServices.CallerArgumentExpression(nameof(n))] string? e = null) { Console.WriteLine(e!.Length + ":" + e.Replace("\n", "|")); return n; }
    }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            ((Action)(() => { /*@a*/if (H.T("a", p) && H.T("b", q)) Console.WriteLine("s"); })).Run2();
            /*@b*/if (H.T("a", p) && H.T("b", q))
            {
                (m +
                    1).Sh();
            }
        }
    }
}
