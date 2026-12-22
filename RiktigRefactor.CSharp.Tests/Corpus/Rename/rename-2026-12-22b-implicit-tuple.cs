// ATTACK a total
// ATTACK b Describe
// ATTACK c Item2
// ATTACK d other
// ATTACK e ToString
// ATTACK f Describe
// ATTACK g second
using System;
static class X
{
    public static string Describe(this (Func<string>, int) t) => "ext";
    public static string Describe<T>(this T t) where T : class => "ext-anon";
}
class P
{
    static void Main()
    {
        int /*@a*/count = 1; int /*@d*/second = 2;
        var t = (count, second);
        Console.WriteLine(t.count + t.second);
        Func<string> /*@b*/fn = () => "local";
        var u = (fn, 1);
        Console.WriteLine(u.Describe());
        int /*@c*/first = 7;
        var v = (9, first);
        Console.WriteLine(v.Item2 + v.first);
        Func<string> /*@e*/ts = () => "fake";
        var w = (ts, 2);
        Console.WriteLine(w.ToString());
        Func<string> /*@f*/an = () => "anon-local";
        var z = new { an };
        Console.WriteLine(z.Describe());
        (int /*@g*/first, int second) named = (1, 2);
        Console.WriteLine(named.first);
    }
}
