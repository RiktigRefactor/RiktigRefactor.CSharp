// ATTACK a Extracted
using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading.Tasks;
static unsafe class Kept
{
    public static int* At;
    public static int Poke() { if (*At == 1) *At = 99; return 0; }
    public static int Read() => *At;
    public static int PokeAt(int value) { if (*At == 1) *At = 99; return value; }
}
struct P
{
    public int X;
    public P(int x) { X = x; Keep(); }
    public unsafe void Keep() { fixed (int* at = &X) Kept.At = at; }
    public int Later() { Kept.Poke(); return X; }
    public void Deconstruct(out int a, out int b) { Kept.Poke(); a = X; b = 2; }
    public int Seen { get { Kept.Poke(); return X; } }
    public int Zed { set { } }
    public int S { get => X; set { X = value; Keep(); } }
    public void Dispose() { Kept.Poke(); Console.WriteLine("disposed " + X); }
    public List<int>.Enumerator GetEnumerator() { Kept.Poke(); return new List<int> { X }.GetEnumerator(); }
    public static int operator +(P p, int y) => p.X + y;
    public static int operator -(in P p, int y) { Kept.Poke(); return p.X + y; }
    public static implicit operator long(in P p) { Kept.Poke(); return p.X; }
    public TaskAwaiter<int> GetAwaiter() { Kept.Poke(); return Task.FromResult(X).GetAwaiter(); }
}
class H { public static P F; public P G; public P Prop { get => G; set { Kept.Poke(); G = value; } } }
struct W { public P G; }
struct R { public int A; public R(int a) { A = a; } }
struct U : IDisposable { public int X; public unsafe U(int x) { X = x; fixed (int* at = &X) Kept.At = at; } public void Dispose() => Console.WriteLine("disposed " + X); }
class Z : IDisposable { public void Dispose() => Kept.Poke(); }
struct P2 { public int X; public unsafe P2(in int x) { X = x; fixed (int* at = &X) Kept.At = at; } }
struct O { public P I; public O(int x) { I = new P(x); I.Keep(); } }
struct O2(int x) { public P I = new P(x); }
record struct O3(int A) { public P I = new P(A); }
record struct O4(P I);
struct O5 { public int X; public unsafe O5() { X = 1; fixed (int* at = &X) Kept.At = at; } }
class Base { public Base(in P p) { Kept.Poke(); Console.WriteLine(p.X); } }
class D : Base { public D() : base(new P(1)) { } }
[InterpolatedStringHandler] struct Handler { public int X; public Handler(int a, int b) { X = 1; } public void AppendLiteral(string s) { } public unsafe void AppendFormatted(int x) { fixed (int* at = &X) Kept.At = at; } }
struct Bag : System.Collections.IEnumerable { public int X; public unsafe void Add(int x) { X = x; fixed (int* at = &X) Kept.At = at; } public System.Collections.IEnumerator GetEnumerator() => null!; }
class Program
{
    static void Main()
    {
        Console.WriteLine(F().Result.X); 
    }
    static async Task<P> F() { try { await Task.Yield(); return /*[a*/new P(1)/*]a*/; } finally { Kept.Poke(); } }
}
