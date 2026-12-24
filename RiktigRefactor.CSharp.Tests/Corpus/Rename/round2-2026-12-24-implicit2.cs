// ATTACK dec Deconstruct
// ATTACK aw GetAwaiter
// ATTACK sel Select
// ATTACK len Length
// ATTACK slice Slice
// ATTACK disp Dispose
// ATTACK dispa DisposeAsync
// ATTACK appf AppendFormatted
// ATTACK addc Add
// ATTACK whr Where
// ATTACK cnt Count
// ATTACK cur Current
// ATTACK idx Chars
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class Pt { public void /*@dec*/Split(out int a, out int b) { a = 1; b = 2; } }
static class PtExt { public static void Deconstruct(this Pt p, out int a, out int b) { a = 7; b = 8; } }
class Aw { public TaskAwaiter<int> /*@aw*/Get2() => Task.FromResult(2).GetAwaiter(); }
static class AwExt { public static TaskAwaiter<int> GetAwaiter(this Aw a) => Task.FromResult(1).GetAwaiter(); }
class Src : IEnumerable<int>
{
    public IEnumerator<int> GetEnumerator() { yield return 1; yield return 2; }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public IEnumerable<int> /*@sel*/Pick(Func<int, int> f) { yield return 99; }
    public IEnumerable<int> /*@whr*/Filter(Func<int, bool> f) { yield return 77; }
}
class Seq
{
    public int Count => 3;
    public int /*@len*/Size => 2;
    public int this[int i] => i;
    public string /*@slice*/Cut(int start, int length) => "cut" + start + length;
}
class Seq2 { public int /*@cnt*/Total => 5; public int this[int i] => i * 10; public int this[Index i] => -1; }
ref struct Res
{
    public void /*@disp*/Close() { Console.WriteLine("closed"); }
}
class ARes : IAsyncDisposable
{
    ValueTask IAsyncDisposable.DisposeAsync() { Console.WriteLine("iface"); return default; }
    public ValueTask /*@dispa*/CloseAsync() { Console.WriteLine("pattern"); return default; }
}
[InterpolatedStringHandler]
ref struct H
{
    public string S;
    public H(int a, int b) { S = ""; }
    public void AppendLiteral(string s) { S += s; }
    public void AppendFormatted<T>(T t) { S += "g" + t; }
    public void /*@appf*/AppendInt(int t) { S += "i" + t; }
}
class Bag : IEnumerable<int>
{
    public string Log = "";
    public IEnumerator<int> GetEnumerator() { yield break; }
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public void Add(long x) => Log += "long" + x;
    public void /*@addc*/Put(int x) => Log += "int" + x;
}
class En { int i; public bool MoveNext() => i++ < 1; public int /*@cur*/Value => 5; }
static class EnExt { extension(En e) { public int Current => 6; } }
class Loop { public En GetEnumerator() => new En(); }
class Str { public int Length => 2; public char /*@idx*/At(int i) => 'z'; }
class P
{
    static void Take(H h) => Console.WriteLine(h.S);
    static async Task<int> Go() => await new Aw();
    static async Task Use() { await using var a = new ARes(); }
    static void Main()
    {
        var (p, q) = new Pt();
        Console.WriteLine(p + q);
        Console.WriteLine(Go().Result);
        var qy = from x in new Src() where x > 0 select x + 1;
        Console.WriteLine(string.Join(",", qy));
        Console.WriteLine(new Seq()[^1]);
        var sq2 = new Seq2();
        Console.WriteLine(sq2[^1]);
        Use().Wait();
        Take($"a{1}");
        Bag b = [5];
        Console.WriteLine(b.Log);
        if (new Seq() is [.., var last]) Console.WriteLine(last);
    }
}
