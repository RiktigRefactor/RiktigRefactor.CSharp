// ATTACK a0 -
// ATTACK a0w - --allow-caller-info-changes
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class X
{
    public static bool Yes() => Environment.TickCount64 != -5;
    public static T Show<T>(T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("<" + e + ">=" + v); return v; }
    public static T Ext<T>(this T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("ext<" + e + ">"); return v; }
    public static void P(string s) { Console.WriteLine("[" + s.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t") + "]"); }
}
[InterpolatedStringHandler]
struct H
{
    public H(int l, int f) { }
    public void AppendLiteral(string s) { }
    public void AppendFormatted<T>(T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("fmt<" + e + ">"); }
    public static void Log(H h) { }
}
class P
{
    static int a = 1, b = 2;
    static void Main()
    {
        /*@a0*//*@a0w*/if (X.Yes())
        {
            if (X.Yes())
            {
                H.Log($"x{a +
                    b}y");
            }
        }
    }
}
