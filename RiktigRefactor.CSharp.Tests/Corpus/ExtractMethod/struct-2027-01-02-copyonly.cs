// ATTACK a Extracted
using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading.Tasks;
static unsafe class Kept
{
    public static int* At;
    public static int Poke() { if (*At == 1) *At = 99; return 0; }
    public static int PokeAt(int value) { if (*At == 1) *At = 99; return value; }
}
interface I { void Keep(); int Get(); int Prop { get; set; } }
struct P : I, IEnumerable<int>, IDisposable, IAsyncDisposable, IEquatable<P>, IComparable<P>, INumberish<P>
{
    public int X;
    public P(int x) { X = x; }
    public unsafe void Keep() { fixed (int* at = &X) Kept.At = at; }
    public int Get() { Keep(); return X; }
    public int Prop { get { Keep(); return X; } set { Keep(); } }
    public int this[int i] { get { Keep(); return i; } }
    public IEnumerator<int> GetEnumerator() { Keep(); return new List<int> { 7 }.GetEnumerator(); }
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    public void Dispose() => Keep();
    public ValueTask DisposeAsync() { Keep(); return default; }
    public override string ToString() { Keep(); return "P"; }
    public override int GetHashCode() { Keep(); return 1; }
    public override bool Equals(object? o) { Keep(); return true; }
    public bool Equals(P o) { Keep(); return true; }
    public int CompareTo(P o) { Keep(); return 0; }
    public static P operator ++(P p) => p;
    public static P operator +(P p, int y) => p;
    public event Action E { add { Keep(); } remove { } }
}
interface INumberish<T> where T : INumberish<T> { static abstract T operator ++(T t); static abstract T operator +(T t, int y); int this[int i] { get; } event Action E; }
static class Ext { public static void Val<T>(this T t) where T : I { t.Keep(); } }
struct Box<T>(T v) { public T V = v; public override string ToString() => V!.ToString()!; public void Go() { V!.ToString(); } }
readonly struct RBox<T>(T v) { public readonly T V = v; public override string ToString() => V!.ToString()!; }
class C<T> where T : I { public struct Inner { public T V; public override string ToString() => V.ToString()!; } }
interface I2 { int S { get; set; } }
struct Q : I2 { int x; public unsafe int S { get => x; set { x = value; fixed (int* at = &x) Kept.At = at; } } }
struct KBox<T> where T : I { public T V; public KBox(T v) { V = v; V.Keep(); } }
class Program
{
    static void Main()
    {
        F(new P(1)); 
    }
    static int Read<T>(T t) => t is P p ? p.X : -1; 
static void F<T>(T t) where T : I { T w = t; object o = t; Console.WriteLine(o is null); H(t);
 static void H(T x) { } /*[a*/Kept.Poke(); Console.WriteLine(Read(t));/*]a*/ }
}
