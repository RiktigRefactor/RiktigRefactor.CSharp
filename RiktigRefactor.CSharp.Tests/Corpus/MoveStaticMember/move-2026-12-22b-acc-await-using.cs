// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
// ATTACK d Q
// ATTACK e Q
// ATTACK f Q
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
class AD : IAsyncDisposable
{
    ValueTask DisposeAsync() { Console.WriteLine("private pattern DisposeAsync"); return default; }
    ValueTask IAsyncDisposable.DisposeAsync() { Console.WriteLine("interface DisposeAsync"); return default; }
    public class P
    {
        public static async Task /*@a*/A() { await using var d = new AD(); }
        public static async Task /*@b*/B() { await using (new AD()) { } }
    }
}
class AE : IAsyncEnumerable<int>
{
    AE GetAsyncEnumerator(CancellationToken ct = default) { Console.WriteLine("private pattern GetAsyncEnumerator"); return this; }
    public ValueTask<bool> MoveNextAsync() => new(false);
    public int Current => 0;
    IAsyncEnumerator<int> IAsyncEnumerable<int>.GetAsyncEnumerator(CancellationToken ct) { Console.WriteLine("interface GetAsyncEnumerator"); return new En(); }
    class En : IAsyncEnumerator<int> { public int Current => 0; public ValueTask<bool> MoveNextAsync() => new(false); public ValueTask DisposeAsync() => default; }
    public class P
    {
        public static async Task /*@c*/C() { await foreach (var x in new AE()) { } }
    }
}
class BD : IAsyncDisposable
{
    protected ValueTask DisposeAsync() { Console.WriteLine("protected pattern DisposeAsync"); return default; }
    ValueTask IAsyncDisposable.DisposeAsync() { Console.WriteLine("interface DisposeAsync"); return default; }
}
class PD : BD
{
    public static async Task /*@d*/D() { await using var d = new PD(); }
}
ref struct RD : IDisposable
{
    void Dispose() { Console.WriteLine("private pattern Dispose"); }
    void IDisposable.Dispose() { Console.WriteLine("interface Dispose"); }
    public class P
    {
        public static void /*@e*/E() { using var d = new RD(); }
    }
}
class EN
{
    public EN GetEnumerator() => this;
    public bool MoveNext() => false;
    public int Current => 0;
    void Dispose() { Console.WriteLine("private enumerator Dispose"); }
    public class P { public static void /*@f*/F() { foreach (var x in new EN()) { } Console.WriteLine("f done"); } }
}
class Q { }
class Prog { static void Main() { AD.P.A().Wait(); AD.P.B().Wait(); AE.P.C().Wait(); PD.D().Wait(); RD.P.E(); EN.P.F(); } }
