// ATTACK a cond2
// ATTACK b cond
// ATTACK c value
// ATTACK d Make2
// ATTACK e Create
// ATTACK f pre2
// ATTACK g zz
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
class Other { public static int /*@a*/cond = 0; public static int unrelated = 0; public static int /*@d*/Create = 0;  public static int /*@f*/pre = 0; }
class Other2 { public static int /*@b*/unrelated = 0; public static int /*@e*/Nope = 0; }
[CollectionBuilder(typeof(Builder), nameof(Other.Create))]
class Bag : IEnumerable<int>
{
    public List<int> L = new();
    public IEnumerator<int> GetEnumerator() => L.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => L.GetEnumerator();
}
static class Builder
{
    public static Bag Create(ReadOnlySpan<int> s) { var b = new Bag(); foreach (var x in s) b.L.Add(x); return b; }
}
[InterpolatedStringHandler]
struct H
{
    public H(int a, int b, string prefix) { Console.Write(prefix); }
    public void AppendLiteral(string s) => Console.Write(s);
    public void AppendFormatted<T>(T t) => Console.Write(t);
}
class P
{
#pragma warning disable CS8963
    static string Check(bool cond, [CallerArgumentExpression(nameof(Other.cond))] string? expr = null) => expr ?? "null";
    static string Check2(bool cond, [CallerArgumentExpression(nameof(Other2.unrelated))] string? expr = null) => expr ?? "null";
    static string Check3(bool /*@c*/v, [CallerArgumentExpression("value")] string? expr = null) => expr ?? "null";
    static string Check4(bool /*@g*/first, bool zz, [CallerArgumentExpression("zz")] string? expr = null) => expr ?? "null";
    static void Log(string pre, [InterpolatedStringHandlerArgument(nameof(Other.pre))] H h) => Console.WriteLine();
    static void Main()
    {
        Console.WriteLine(Check(1 > 0));
        Console.WriteLine(Check2(2 > 0));
        Console.WriteLine(Check3(3 > 0));
        Console.WriteLine(Check4(4 > 0, 5 > 0));
        Bag b = [1, 2]; Console.WriteLine(b.L.Count);
        Log(">", $"x{1}");
    }
}
