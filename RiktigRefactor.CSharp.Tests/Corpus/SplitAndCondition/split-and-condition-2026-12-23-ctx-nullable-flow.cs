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
static class NF
{
    static bool TryGet(bool ok, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out string? s) { s = ok ? "v" : null; return ok; }
    static bool Maybe(bool ok, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out string s) { s = ok ? "w" : null!; return ok; }
    public static void Run(bool p, bool q, string? s)
    {
        /*@a*/if (s != null && s.Length > 0) Console.WriteLine(s.Length);
        /*@b*/if (s is not null && TryGet(q, out var t)) Console.WriteLine(s.Length + t.Length);
        string? u = null;
        /*@c*/if (H.T("a", p) && (u = s) != null) Console.WriteLine(u.Length);
        /*@d*/if (TryGet(p, out var t2) && Maybe(q, out var t3) && t2.Length == t3.Length) Console.WriteLine(t2 + t3);
        /*@e*/if (!string.IsNullOrEmpty(s) && s[0] == 'a') Console.WriteLine(s);
        /*@f*/if (s?.Length > 0 && s.Length < 5) Console.WriteLine(s.Length);
    }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            NF.Run(p, q, m == 3 ? null : new string('a', m));
        }
    }
}
