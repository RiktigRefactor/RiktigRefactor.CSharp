// ATTACK a N2.Q
// ATTACK b N2.Q
// ATTACK c N2.Q
// ATTACK d N2.Q
// ATTACK e N2.Q
// ATTACK f N2.Q
// ATTACK g N2.Q
// ATTACK h N2.Q
// ATTACK i N2.Q
// ATTACK j N2.Q
// ATTACK k N2.Q
// ATTACK l N2.Q
// ATTACK m N2.Q
// ATTACK n N2.Q
// ATTACK o N2.Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
namespace N0
{
    public class O { public int v; }
    public struct V { public int v; }
    public class L : IEnumerable { public IEnumerator GetEnumerator() { yield break; } }
    public class Aw { }
    public class AD { public Aw DisposeAsync() => new Aw(); }
    public class AE { public AE GetAsyncEnumerator(CancellationToken ct = default) => this; public Aw MoveNextAsync() => new Aw(); public int Current => 0; }
    public static class Hold { public static int x; }
}
namespace N1
{
    using N0;
    public static class Near
    {
        public static IEnumerator<int> GetEnumerator(this O o) { Console.WriteLine("near enum"); yield break; }
        public static void Deconstruct(this O o, out int a, out int b) { Console.WriteLine("near decon"); a = 1; b = 2; }
        public static TaskAwaiter<int> GetAwaiter(this O o) { Console.WriteLine("near await"); return Task.FromResult(1).GetAwaiter(); }
        public static TaskAwaiter<bool> GetAwaiter(this Aw o) { Console.WriteLine("near aw"); return Task.FromResult(false).GetAwaiter(); }
        public static void Add(this L l, int x) => Console.WriteLine("near Add");
        public static O Select(this O o, Func<int, int> f) { Console.WriteLine("near Select"); return o; }
        public static ref int GetPinnableReference(this O o) { Console.WriteLine("near pin"); return ref Hold.x; }
        public static AE GetAsyncEnumerator(this O o, CancellationToken ct = default) { Console.WriteLine("near aenum"); return new AE(); }
        extension(V o)
        {
            public static V operator +(V a, V b) { Console.WriteLine("near +"); return a; }
            public static V operator -(V a) { Console.WriteLine("near unary -"); return a; }
            public static bool operator ==(V a, V b) { Console.WriteLine("near =="); return true; }
            public static bool operator !=(V a, V b) { Console.WriteLine("near !="); return false; }
            public static V operator ++(V a) { Console.WriteLine("near ++"); return a; }
            public int Prop { get { Console.WriteLine("near Prop"); return 1; } set { Console.WriteLine("near Prop set"); } }
        }
    }
    public class P
    {
        public static void /*@a*/A(O o) { foreach (var x in o) { } }
        public static void /*@b*/B(O o) { var (a, b) = o; }
        public static async Task /*@c*/C(O o) { await o; }
        public static void /*@d*/D() { var l = new L { 5 }; }
        public static void /*@e*/E(O o) { var r = from x in o select x; }
        public static unsafe void /*@f*/F(O o) { fixed (int* p = o) { } }
        public static async Task /*@g*/G() { await using var d = new AD(); }
        public static async Task /*@h*/H() { await foreach (var x in new AE()) { } }
        public static async Task /*@i*/I(O o) { await foreach (var x in o) { } }
        public static void /*@j*/J(V v) { v += v; }
        public static void /*@k*/K(V v) { var w = -v; v++; }
        public static void /*@l*/Ll(V v) { Console.WriteLine((v, 1) == (v, 1)); }
        public static void /*@m*/M(V v) { Console.WriteLine(v is { Prop: 1 }); }
        public static void /*@n*/N(V v) { v.Prop = 2; v.Prop += 1; }
        public static void /*@o*/Oo() { L l = [5]; }
    }
    class Prog { static void Main() { var o = new O(); var v = new V(); P.A(o); P.B(o); P.C(o).Wait(); P.D(); P.E(o); P.F(o); P.G().Wait(); P.H().Wait(); P.I(o).Wait(); P.J(v); P.K(v); P.Ll(v); P.M(v); P.N(v); P.Oo(); } }
}
namespace N2 { public class Q { } }
public static class Far
{
    public static IEnumerator<int> GetEnumerator(this N0.O o) { Console.WriteLine("far enum"); yield break; }
    public static void Deconstruct(this N0.O o, out int a, out int b) { Console.WriteLine("far decon"); a = 1; b = 2; }
    public static TaskAwaiter<int> GetAwaiter(this N0.O o) { Console.WriteLine("far await"); return Task.FromResult(1).GetAwaiter(); }
    public static TaskAwaiter<bool> GetAwaiter(this N0.Aw o) { Console.WriteLine("far aw"); return Task.FromResult(false).GetAwaiter(); }
    public static void Add(this N0.L l, int x) => Console.WriteLine("far Add");
    public static N0.O Select(this N0.O o, Func<int, int> f) { Console.WriteLine("far Select"); return o; }
    public static ref int GetPinnableReference(this N0.O o) { Console.WriteLine("far pin"); return ref N0.Hold.x; }
    public static N0.AE GetAsyncEnumerator(this N0.O o, CancellationToken ct = default) { Console.WriteLine("far aenum"); return new N0.AE(); }
    extension(N0.V o)
    {
        public static N0.V operator +(N0.V a, N0.V b) { Console.WriteLine("far +"); return a; }
        public static N0.V operator -(N0.V a) { Console.WriteLine("far unary -"); return a; }
        public static bool operator ==(N0.V a, N0.V b) { Console.WriteLine("far =="); return true; }
        public static bool operator !=(N0.V a, N0.V b) { Console.WriteLine("far !="); return false; }
        public static N0.V operator ++(N0.V a) { Console.WriteLine("far ++"); return a; }
        public int Prop { get { Console.WriteLine("far Prop"); return 1; } set { Console.WriteLine("far Prop set"); } }
    }
}
