// ATTACK a Extracted
using System; using System.Collections; using System.Collections.Generic; using System.Diagnostics.CodeAnalysis; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading.Tasks;
static unsafe class Kept
{
    public static int* At;
    public static int Poke() { if (*At == 1) *At = 99; return 0; }
    public static int Keep(ref int x) { fixed (int* at = &x) At = at; return x; }
    public static int KeepIn(in int x) { fixed (int* at = &x) At = at; return x; }
    public static int KeepReadOnly(ref readonly int x) { fixed (int* at = &x) At = at; return x; }
    public static int KeepAny<T>(in T x) { At = (int*)Unsafe.AsPointer(ref Unsafe.AsRef(in x)); return 0; }
    public static int KeepSpan(Span<int> x) { fixed (int* at = x) At = at; return 0; }
    public static int KeepParams(params ReadOnlySpan<int> x) { fixed (int* at = x) At = at; return 0; }
    public static int KeepPointer(int* x) { At = x; return 0; }
    public static void Out(out int x) { x = 1; fixed (int* at = &x) At = at; }
    public static void KeepRef(TypedReference r) { At = (int*)Unsafe.AsPointer(ref __refvalue(r, int)); }
    public static int Log(Handler h) => 0;
    public static int LogIn(in Handler h) => 0;
}
[InterpolatedStringHandler] struct Handler
{
    public Handler(int a, int b) { } public Handler(int a, int b, in P p) { Kept.KeepAny(in p); } 
    public void AppendLiteral(string s) { } public void AppendFormatted(in int x) { Kept.KeepIn(in x); } public void AppendFormatted(in P p) { Kept.KeepAny(in p); } }
struct Conv { public static implicit operator Conv(in int x) { Kept.KeepIn(in x); return default; } public static implicit operator Conv(in P p) { Kept.KeepAny(in p); return default; } 
  public static int operator +(Conv c, in int x) => Kept.KeepIn(in x); public static int operator +(Conv c, in P p) => Kept.KeepAny(in p); }
class Bag : IEnumerable { public void Add(in int x) => Kept.KeepIn(in x); public void Add(in P p) => Kept.KeepAny(in p); public IEnumerator GetEnumerator() => null!; }
struct Inner { public int Y; public Inner(int y) { Y = y; } public int Plain { get => Y; set => Y = value; } public void Set(int y) { Y = y; } }
struct Coll : IEnumerable { public int Y; public Coll() { Y = 1; } public IEnumerator GetEnumerator() => null!; }
struct Leaky { public int Y; public int Leak() => Kept.Keep(ref Y); public override string ToString() { Kept.Keep(ref Y); return "L"; } }
struct LeakyCtor { public int Y; public LeakyCtor(int y) { Y = y; Kept.Keep(ref Y); } }
interface ILeak { int Leak(); }
delegate int Keeper(ref int x);
static class Ext
{
    public static int KeepExt(this ref int x) => Kept.Keep(ref x);
    public static int KeepExtIn(this in P p) => Kept.KeepAny(in p);
    public static void Add(this ref Coll c, int x) { c.Y = x; Kept.Keep(ref c.Y); }
    public static void Deconstruct(this in P p, out int a, out int b) { a = 1; b = Kept.KeepAny(in p); }
    public static IEnumerator<int> GetEnumerator(this in P p) { Kept.KeepAny(in p); return new List<int>().GetEnumerator(); }
    extension(in P p) { public int ExtProp => Kept.KeepAny(in p); public static int operator -(in P q, int y) => Kept.KeepAny(in q); }
    extension(ref Inner i) { public int ExtSet { set { i.Y = value; Kept.Keep(ref i.Y); } } public void operator +=(int x) { Kept.Keep(ref i.Y); } public void operator ++() { Kept.Keep(ref i.Y); } }
}
struct P { public int X; public P(int x) { X = x; } public int Twice() => X * 2; public double Half => X / 2.0; public override string ToString() => $"{X} {Half}"; public P Plus(P o) => new P(X + o.X); public static P operator +(P a, P b) => a.Plus(b); }

class Program
{
    static void Main()
    {
        P p = new P(1); int q = 1; Kept.Keep(ref q);
        p += p; _ = p.ToString();
        /*[a*/Kept.Poke(); int s = p.X + p.Twice();/*]a*/
        Console.WriteLine($"{s} {q}");
    }
}
