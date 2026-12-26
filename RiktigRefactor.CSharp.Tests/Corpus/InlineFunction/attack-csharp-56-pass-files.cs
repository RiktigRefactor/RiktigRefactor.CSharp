// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
#define TRACE_ME
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using NsA;
using Num = System.Int64;
static class Lib
{
    static int secret = 3;
    public static int scale = 2;
    public static int Twice(int value) => value.Double();
    public static int Big(int value)
    {
        Num wide = value;
        wide *= 1_000_000;
        return (int)(wide / 1_000);
    }
    public static int Scaled(int value)
    {
        var s = scale;
        return value * s;
    }
    public static int Hidden(int value)
    {
        var t = value + secret;
        return t;
    }
    public static int Traced(List<int> items)
    {
        var sum = items.Select(x => { Tracer.T(x); return x; }).Sum();
        return sum;
    }
    public static int Traced2(int value)
    {
        Tracer.T(value);
        return value + 1;
    }
    public static string Where(int value)
    {
        var path = Tracer.File();
        return System.IO.Path.GetFileName(path) + value;
    }
    public static string Who(int value)
    {
        var who = Tracer.Member();
        return who + value;
    }
}
static class Tracer
{
    [Conditional("TRACE_ME")] public static void T(int x) => Console.WriteLine("trace " + x);
    public static string File([CallerFilePath] string f = "") => f;
    public static string Member([CallerMemberName] string m = "") => m;
}
//// FILE Caller.cs
using System;
using System.Collections.Generic;
using NsB;
using Num = System.Int32;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int scale = 100;
    static void Main()
    {
        var a = Lib./*@a*/Twice(5);
        L(a);
        var b = Lib./*@b*/Big(5000);
        L(b);
        var c = Lib./*@c*/Scaled(5);
        L(c);
        var d = Lib./*@d*/Hidden(5);
        L(d);
        var e = Lib./*@e*/Traced(new List<int> { 1, 2 });
        L(e);
        var f = Lib./*@f*/Traced2(5);
        L(f);
        var g = Lib./*@g*/Where(1);
        L(g);
        var h = Lib./*@h*/Who(1);
        L(h);
    }
}
//// FILE Ext.cs
namespace NsA { static class E { public static int Double(this int v) => v * 2; } }
namespace NsB { static class E { public static int Double(this int v) => v * 200; } }
