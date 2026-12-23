// ATTACK a -
using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
    public static string Esc(string? s)
    {
        if (s == null) return "<null>";
        var sb = new StringBuilder();
        foreach (var c in s)
        {
            if (c == ' ') sb.Append('_');
            else if (c > 32 && c < 127) sb.Append(c);
            else sb.Append("\\u" + ((int)c).ToString("x4"));
        }
        return sb.ToString();
    }
    public static void Show(string? s) { Console.WriteLine(Esc(s)); }
    public static void Show(ReadOnlySpan<byte> s) { Console.WriteLine(Esc(Encoding.UTF8.GetString(s))); }
    public static bool Chk(object? v, [CallerArgumentExpression("v")] string? e = null) { Console.WriteLine(Esc(e)); return true; }
    public static T Ext<T>(this T v, [CallerArgumentExpression("v")] string? e = null) { Console.WriteLine(Esc(e)); return v; }
}
class FE { public FE(int v) { } }
static class FEX { public static IEnumerator<int> GetEnumerator(this FE f, [CallerArgumentExpression("f")] string? e = null) { H.Show(e); yield break; } public static void Deconstruct(this FE f, out int a, out int b, [CallerArgumentExpression("f")] string? e = null) { H.Show(e); a = b = 0; } }
class P
{
    static bool T(string s, bool r) => H.T(s, r);
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            /*@a*/if (T("a", p) && T("b", q))
            {
                foreach (var z in new FE(m +
                    1)) { }
            }
        }
    }
}
