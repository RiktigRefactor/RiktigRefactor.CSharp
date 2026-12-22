// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
// ATTACK g Q
// ATTACK h Q
// ATTACK i Q
// ATTACK j Q
// ATTACK k Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
class My
{
    public My Select(Func<int, int> f, [CallerFilePath] string p = "") { Console.WriteLine("select " + Path.GetFileName(p)); return this; }
    public My Where(Func<int, bool> f, [CallerMemberName] string m = "", [CallerFilePath] string p = "") { Console.WriteLine("where " + m + Path.GetFileName(p)); return this; }
}
class CE : IEnumerable<int>
{
    public void Add(int x, [CallerFilePath] string p = "") => Console.WriteLine("ce-add " + Path.GetFileName(p));
    public IEnumerator<int> GetEnumerator() { yield break; }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
[InterpolatedStringHandler]
struct H
{
    public H(int l, int f) { }
    public void AppendLiteral(string s, [CallerFilePath] string p = "") => Console.WriteLine("lit " + Path.GetFileName(p));
    public void AppendFormatted<T>(T v, [CallerFilePath] string p = "") => Console.WriteLine("fmt " + Path.GetFileName(p));
}
class O { }
class Ix { public int Length => 3; public int this[int i, [CallerFilePath] string p = ""] { get { Console.WriteLine("ix " + Path.GetFileName(p)); return 0; } set { Console.WriteLine("ixset " + Path.GetFileName(p)); } } }
class AD { public ValueTask DisposeAsync([CallerFilePath] string p = "") { Console.WriteLine("adispose " + Path.GetFileName(p)); return default; } }
class AE
{
    public AE GetAsyncEnumerator(CancellationToken ct = default, [CallerFilePath] string p = "") { Console.WriteLine("aenum " + Path.GetFileName(p)); return this; }
    public ValueTask<bool> MoveNextAsync() => new(false);
    public int Current => 0;
}
static class X
{
    public static TaskAwaiter<int> GetAwaiter(this O o, [CallerFilePath] string p = "") { Console.WriteLine("await " + Path.GetFileName(p)); return Task.FromResult(1).GetAwaiter(); }
    public static IEnumerator<int> GetEnumerator(this O o, [CallerFilePath] string p = "") { Console.WriteLine("enum " + Path.GetFileName(p)); yield break; }
    public static void Take(H h) { }
    public static IEnumerable<int> Select(this int[] s, Func<int, int> f, [CallerArgumentExpression("s")] string e = "") { Console.WriteLine("cae " + e); return s; }
}
class P
{
    public static int[] Items = { 1 };
    public static void /*@a*/A(My m) { var r = from x in m select x + 1; }
    public static void /*@b*/B(My m) { var r = from x in m where x > 0 select x; }
    public static void /*@c*/C() { CE c = [1]; }
    public static void /*@d*/D() { X.Take($"lit{1}"); }
    public static async Task /*@e*/E(O o) { await Task.Yield(); X.Take($"{2}"); }
    public static void /*@f*/F(O o) { foreach (var x in o) { } }
    public static void /*@g*/G(Ix ix) { _ = ix[1]; ix[2] += 1; }
    public static void /*@h*/H(Ix ix) { var y = new List<Ix> { ix }; ix[0] = 1; ix[0]++; }
    public static async Task /*@i*/I() { await using var d = new AD(); }
    public static async Task /*@j*/J() { await foreach (var x in new AE()) { } }
    public static void /*@k*/K() { var r = from x in Items select x; }
    static void Main() { var m = new My(); A(m); B(m); C(); D(); E(new O()).Wait(); F(new O()); G(new Ix()); H(new Ix()); I().Wait(); J().Wait(); K(); }
}
//// FILE Q.cs
class Q { }
