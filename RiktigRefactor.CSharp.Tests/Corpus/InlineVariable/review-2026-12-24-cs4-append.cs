// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
[InterpolatedStringHandler] public ref struct LazyHandler
{
    public LazyHandler(int l, int f, out bool on) { on = false; }
    public LazyHandler(int l, int f, bool enabled, out bool on) { on = enabled; }
    public bool AppendLiteral(string s) => true;
    public bool AppendFormatted<T>(T t) => true;
}
static class Lazy { public static void Log(bool on, [InterpolatedStringHandlerArgument("on")] LazyHandler h) { } }
class P
{
    static int calls;
    static int Compute() { calls++; return 7; }
    static int Twice(int x) => 2 * x;
    [Conditional("NEVER_DEFINED")] static void Log(int x) { }
    static void Main()
    {
        var /*@a*/value = Compute();
        new System.Text.StringBuilder().Append($"v {value}");
        Console.WriteLine(calls);
    }
}
