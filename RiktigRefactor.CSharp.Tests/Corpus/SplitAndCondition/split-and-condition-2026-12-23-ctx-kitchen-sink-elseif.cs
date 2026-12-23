// ATTACK a -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
static class KS
{
    static bool F(int n, out int v) { v = n * 2; return true; }
    public static IEnumerable<string> Run(bool p, bool q, int m)
    {
        if (m == 0) yield return "zero";
        else /*@a*/if (H.T("a", p) && F(m, out var x) && F(x, out int y) && H.T("b", q))
        {
            yield return "x" + x;
            for (var i = 0; i < 2; i++)
            {
                if (i == 1) yield break;
                yield return "y" + y;
            }
        }
        yield return "end";
    }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            Console.WriteLine(string.Join(",", KS.Run(p, q, m)));
        }
    }
}
