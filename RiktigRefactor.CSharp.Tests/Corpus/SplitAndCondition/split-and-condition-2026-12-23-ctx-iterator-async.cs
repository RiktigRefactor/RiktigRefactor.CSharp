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
static class IA
{
    public static IEnumerable<int> It(bool p, bool q) { /*@a*/if (H.T("a", p) && H.T("b", q)) { yield return 1; yield break; } yield return 2; }
    public static async Task<int> As(bool p, bool q) { /*@b*/if (await Task.FromResult(H.T("a", p)) && await Y(q)) { await Task.Yield(); return 1; } return 2; }
    static async Task<bool> Y(bool q) { await Task.Yield(); return H.T("y", q); }
    public static async IAsyncEnumerable<int> AI(bool p, bool q) { /*@c*/if (H.T("a", p) && await Y(q)) yield return 1; await Task.Yield(); yield return 2; }
    public static async Task Drain(bool p, bool q) { await foreach (var z in AI(p, q)) Console.WriteLine(z); }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            Console.WriteLine(string.Join(",", IA.It(p, q))); Console.WriteLine(IA.As(p, q).GetAwaiter().GetResult()); IA.Drain(p, q).GetAwaiter().GetResult();
        }
    }
}
