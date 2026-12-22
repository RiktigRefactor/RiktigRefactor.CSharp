// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
class L : IEnumerable
{
    public void Add(int x, [CallerArgumentExpression("x")] string e = "") => Console.WriteLine("add " + e);
    public IEnumerator GetEnumerator() => throw new Exception();
    public int this[int i, [CallerArgumentExpression("i")] string e = ""] { get { Console.WriteLine("idx " + e); return 0; } }
}
[InterpolatedStringHandler]
struct H
{
    public H(int l, int f) { }
    public void AppendLiteral(string s) { }
    public void AppendFormatted<T>(T v, [CallerArgumentExpression("v")] string e = "") => Console.WriteLine("hole " + e);
}
static class X
{
    public static void Chk(this int v, [CallerArgumentExpression("v")] string e = "") => Console.WriteLine("ext " + e);
    public static void Take(H h) { }
}
class P
{
    public static int /*@a*/F = 3;
    public static int /*@b*/G => 4;
    public const int /*@c*/K = 5;
    public static int Rate = 2;
    public static void /*@d*/Body() { var l = new L { Rate }; X.Take($"{Rate}"); Rate.Chk(); _ = l[Rate]; }
}
class Q { }
class Prog
{
    static void Main()
    {
        var l = new L { P.F, P.G, P.K };
        X.Take($"a{P.F}b{P.G}c{P.K}");
        P.F.Chk(); P.G.Chk(); P.K.Chk();
        _ = l[P.F]; _ = l[P.G]; _ = l[P.K];
        P.Body();
    }
}
