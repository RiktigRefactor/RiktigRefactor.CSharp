// ATTACK a Items
// ATTACK b Close
// ATTACK c Insert
// ATTACK d hidden
// ATTACK e labs
// ATTACK f Wait
// ATTACK g Parts
// ATTACK h other
// ATTACK i Size
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
class Seq
{
    public IEnumerator<int> /*@a*/Get\u00ADEnumerator() { yield return 100; }
    public void /*@c*/\u0041dd(string s) => Console.WriteLine("add " + s);
    System.Collections.IEnumerator Old() => null!;
}
class Seq2 : System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() { yield break; } public void A\u200Ddd(string s) => Console.WriteLine("add2 " + s); }
ref struct R { public void /*@b*/Dis\u00ADpose() => Console.WriteLine("disposed"); }
class T { private int /*@d*/sec\u00ADret() => 1; public int U() => secret(); }
static class Acc { [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "secret")] public static extern int Get(T t); }
static class N { [DllImport("libc")] public static extern int /*@e*/a\u00ADbs(int x); }
class Aw { public TaskAwaiter<int> /*@f*/Get\u0041waiter() => Task.FromResult(3).GetAwaiter(); }
class D { public void /*@g*/Decon\u200Dstruct(out int a, out int b) { a = 1; b = 2; } }
class L { public int /*@i*/Len\u00ADgth => 4; public int this[int i] => i; }
class P
{
    static async Task<int> Run() => await new Aw();
    static void Main()
    {
        foreach (var x in new Seq()) Console.WriteLine(x);
        var s2 = new Seq2 { "z" };
        using (var r = new R()) { }
        Console.WriteLine(Acc.Get(new T()) + N.abs(-3) + Run().Result);
        var (a, b) = new D(); Console.WriteLine(a + b);
        dynamic dy = new L(); int /*@h*/Len\u00ADgth = 0;
        Console.WriteLine(new L()[^1] + dy.Length + Length);
    }
}
