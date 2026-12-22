// ATTACK a DisposeAsync
// ATTACK b GetAsyncEnumerator
// ATTACK c MoveNextAsync
// ATTACK d Close
// ATTACK e Items
// ATTACK f Current
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
class Res : IAsyncDisposable
{
    public ValueTask /*@a*/CloseAsync() { Console.WriteLine("pattern close"); return default; }
    ValueTask IAsyncDisposable.DisposeAsync() { Console.WriteLine("iface dispose"); return default; }
}
class Res2
{
    public ValueTask /*@d*/DisposeAsync() { Console.WriteLine("res2"); return default; }
}
class AE
{
    int i;
    public ValueTask<bool> /*@c*/Next() => new(i++ < 2);
    public ValueTask<bool> MoveNextAsync() => new(i++ < 1);
    public int Current => i;
    public string /*@f*/Cur => "cur" + i;
}
class Seq : IAsyncEnumerable<int>
{
    public AE /*@b*/All(CancellationToken t = default) => new AE();
    async IAsyncEnumerator<int> IAsyncEnumerable<int>.GetAsyncEnumerator(CancellationToken t) { await Task.Yield(); yield return 50; }
}
class Seq2 { public AE /*@e*/GetAsyncEnumerator() => new AE(); }
class P
{
    static async Task Run()
    {
        await using (var r = new Res()) { }
        await using (var r = new Res2()) { }
        await foreach (var x in new Seq()) Console.WriteLine(x);
        await foreach (var x in new Seq2()) Console.WriteLine(x);
    }
    static void Main() => Run().Wait();
}
