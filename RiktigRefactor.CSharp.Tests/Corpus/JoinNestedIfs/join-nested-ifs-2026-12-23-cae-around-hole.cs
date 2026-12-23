// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class X
{
    public static int i;
    public static bool Yes() => Environment.TickCount64 != -5;
    public static bool A() { Console.Write("A "); return (i & 1) != 0; }
    public static bool B() { Console.Write("B "); return (i & 2) != 0; }
    public static void S() { Console.Write("S "); }
    public static T Show<T>(T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("<" + e + ">"); return v; }
    public static T Ext<T>(this T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("ext<" + e + ">"); return v; }
    public static void Run(Action v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("run<" + e + ">"); for (i = 0; i < 4; i++) { v(); Console.WriteLine(); } }
    public static void Plain(Action v) { for (i = 0; i < 4; i++) { v(); Console.WriteLine(); } }
}
[InterpolatedStringHandler]
struct H
{
    public H(int l, int f) { }
    public void AppendLiteral(string s) { }
    public void AppendFormatted<T>(T v, [CallerArgumentExpression(nameof(v))] string e = "") { Console.WriteLine("fmt<" + e + ">"); }
    public static void Log(H h, [CallerArgumentExpression(nameof(h))] string e = "") { Console.WriteLine("log<" + e + ">"); }
}
class P
{
    static void Main()
    {
        H.Log($"x{X.Yes() && ((Func<bool>)(() => { /*@a*//*@aw*/if (X.A()) { if (X.B()) { X.S(); } } return true; }))()}y");
    }
}
