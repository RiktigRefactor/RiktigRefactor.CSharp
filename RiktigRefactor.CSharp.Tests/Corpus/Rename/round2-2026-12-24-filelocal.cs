// ATTACK a GetEnumerator
// ATTACK b Add
// ATTACK c Deconstruct
// ATTACK d GetAwaiter
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
interface IRun { void Run(); }
class Coll : IEnumerable<int>
{
    public string Log = "";
    IEnumerator<int> IEnumerable<int>.GetEnumerator() { yield return 1; }
    IEnumerator IEnumerable.GetEnumerator() { yield return 1; }
    public IEnumerator<int> /*@a*/Twos() { yield return 2; }
    public void Add(long x) => Log += "long" + x;
    public void /*@b*/Put(int x) => Log += "int" + x;
}
class Pt { public void /*@c*/Split(out int a, out int b) { a = 1; b = 2; } }
static class PtExt { public static void Deconstruct(this Pt p, out int a, out int b) { a = 7; b = 8; } }
class Aw { public TaskAwaiter<int> /*@d*/Get2() => Task.FromResult(2).GetAwaiter(); }
static class AwExt { public static TaskAwaiter<int> GetAwaiter(this Aw a) => Task.FromResult(1).GetAwaiter(); }
file class Runner : IRun
{
    public void Run()
    {
        foreach (var x in new Coll()) Console.WriteLine(x);
        var c = new Coll { 5 };
        Console.WriteLine(c.Log);
        var (p, q) = new Pt();
        Console.WriteLine(p + q);
        Console.WriteLine(Go().Result);
    }
    async Task<int> Go() => await new Aw();
}
class P
{
    static IRun Make() => new Runner();
    static void Main() { Make().Run(); }
}
