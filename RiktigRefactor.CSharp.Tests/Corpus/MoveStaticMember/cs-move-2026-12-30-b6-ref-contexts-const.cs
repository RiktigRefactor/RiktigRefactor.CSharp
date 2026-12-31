// ATTACK a N.Q
// ATTACK b N.Q --widen-accessibility
using System;
class TagAttribute : Attribute { public int V; public TagAttribute(int v) { V = v; } public int N { get; set; } }
enum E { A = P.K, B = P.K + 1, C }
[System.Runtime.CompilerServices.InlineArray(P.K)] struct IA { int e; }
unsafe struct FB { public fixed int a[P.K]; }
class Bse { public int V; public Bse(int v) { V = v; } }
class D(int z = P.K) : Bse(P.K + z) { public D() : this(P.K) { } }
[Tag(P.K, N = P.J)] class P
{
    public const int /*@a*/K = 3; const int /*@b*/J = 4, J2 = J + 1; const int L = K * J2;
    static int Sw(int x) => x switch { K => 1, > K and < L => 2, _ => 3 };
    static int Gt(int x) { switch (x) { case 0: goto case K; case K: return 5; case J: return 6; default: return 0; } }
    static unsafe void Main()
    {
        Console.WriteLine((int)E.C + " " + sizeof(IA) + sizeof(FB) + new D().V + new D(2).V + Sw(3) + Sw(5) + Sw(99) + Gt(0) + Gt(4) + L + J2);
        var f = (int x = K) => x; Console.WriteLine(f()); Span<int> s = stackalloc int[K]; Console.WriteLine(s.Length + (1 is not K ? "n" : "y") + ((TagAttribute)typeof(P).GetCustomAttributes(false)[^1]).N);
        byte b = K; const short sh = K + J; Console.WriteLine(b + sh); long l = K; object o = K; Console.WriteLine(o.GetType()); if (l is K) Console.WriteLine("lk");
        int x = 1; Console.WriteLine(x is >= K or J ? 1 : 2);
        static int Loc(int q = J) => q; Console.WriteLine(Loc());
    }
}
namespace N { class Q { } }
