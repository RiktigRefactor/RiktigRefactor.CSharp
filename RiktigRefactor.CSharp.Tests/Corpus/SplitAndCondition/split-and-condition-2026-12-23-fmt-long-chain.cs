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
class P
{
    static bool T(string s, bool r) => H.T(s, r);
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            /*@a*/if (T("0", m != 0 || p) && T("1", m != 1 || p) && T("2", m != 2 || p) && T("3", m != 3 || p) && T("4", m != 4 || p) && T("5", m != 0 || p) && T("6", m != 1 || p) && T("7", m != 2 || p) && T("8", m != 3 || p) && T("9", m != 4 || p) && T("10", m != 0 || p) && T("11", m != 1 || p) && T("12", m != 2 || p) && T("13", m != 3 || p) && T("14", m != 4 || p) && T("15", m != 0 || p) && T("16", m != 1 || p) && T("17", m != 2 || p) && T("18", m != 3 || p) && T("19", m != 4 || p) && T("20", m != 0 || p) && T("21", m != 1 || p) && T("22", m != 2 || p) && T("23", m != 3 || p) && T("24", m != 4 || p) && T("25", m != 0 || p) && T("26", m != 1 || p) && T("27", m != 2 || p) && T("28", m != 3 || p) && T("29", m != 4 || p) && T("30", m != 0 || p) && T("31", m != 1 || p) && T("32", m != 2 || p) && T("33", m != 3 || p) && T("34", m != 4 || p) && T("35", m != 0 || p) && T("36", m != 1 || p) && T("37", m != 2 || p) && T("38", m != 3 || p) && T("39", m != 4 || p)) Console.WriteLine("s");
        }
    }
}
