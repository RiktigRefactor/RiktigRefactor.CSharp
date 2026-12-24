// ATTACK pa Extracted9
// ATTACK pb Extracted9
// ATTACK pc Extracted9
// ATTACK a Extracted9
// ATTACK b Extracted9
// ATTACK c Extracted9
// ATTACK d Extracted9
// ATTACK e Extracted9
// ATTACK f Extracted9
// ATTACK g Extracted9
// ATTACK h Extracted9
// ATTACK i Extracted9
// ATTACK j Extracted9
// ATTACK k Extracted9
// ATTACK l Extracted9
// ATTACK m Extracted9
// ATTACK n Extracted9
// ATTACK o Extracted9
// ATTACK q Extracted9
// ATTACK r Extracted9
// ATTACK s Extracted9
// ATTACK t Extracted9
// ATTACK u Extracted9
// ATTACK v Extracted9
// ATTACK w Extracted9
// ATTACK x Extracted9
// ATTACK y Extracted9
// ATTACK z Extracted9
// ATTACK aa Extracted9
// ATTACK ab Extracted9
using System;
using System.Collections.Generic;
using System.Linq;
struct Buf { public int N; public int Next() => ++N; public void Dispose() => P.Log(N); }
ref struct Holder { public ref int R; public Holder(ref int r) { R = ref r; } }
struct Acc : IDisposable { public int N; public Acc(int n) { N = n; } public int Bump() => ++N; public void Dispose() => P.Log(N); }
class On(Action a) : IDisposable { public void Dispose() => a(); }
class Prim(int seed) { public int Next(bool b) { /*[pa*/if (b) return seed; seed++; return seed;/*]pa*/ } public int Seed => seed; }
struct Pt { public int X; public int Go(bool b) { /*[pb*/if (b) return X; X += 5; return X;/*]pb*/ } public readonly int Ro() { /*[pc*/if (X > 3) return X; return 0;/*]pc*/ } }
class P
{
    static readonly List<object> log = new();
    public static void Log(object o) => log.Add(o);
    static int F1(int n) { using var a = new Acc(n); /*[a*/if (n == 0) return a.Bump(); return a.Bump() + a.N;/*]a*/ }
    static int F2(int n) { var x = n; using var o = new On(() => Log(x)); /*[b*/x = 9; return x;/*]b*/ }
    static int F3(int n) { var x = n; ref var r = ref x; using var o = new On(() => Log("o")); /*[c*/r = 5; if (n == 0) return 1; return x;/*]c*/ }
    static int F4(int n) { var x = n; var h = new Holder(ref x); /*[d*/h.R = 8; if (n == 0) return 1; return x;/*]d*/ }
    static int F5(int n) { var b = new Buf(); b.Next(); /*[e*/if (n == 0) return b.Next(); b.Next(); return b.Next() + b.N;/*]e*/ }
    static int F6(in int n) { /*[f*/if (n == 0) return 1; Bump(); return n;/*]f*/ }
    static int cell = 3;
    static void Bump() => cell++;
    static int F7(int n) { int late; if (n > 2) late = 1; /*[g*/late = 4; if (n == 0) return late; return late + n;/*]g*/ }
    static int F8(int n) { /*[h*/int Local(int k) { if (k == 0) return 1; return k * Local(k - 1); } if (n < 0) return 0; return Local(n);/*]h*/ }
    static int F9(int n) { /*[i*/var q = Enumerable.Range(0, n).Where(v => { if (v % 2 == 0) return true; return false; }); if (n == 0) return -1; return q.Count();/*]i*/ }
    static Func<int> F10(int n) { /*[j*/n++; if (n == 0) return () => 0; return () => n++;/*]j*/ }
    static int F11(int[] a) { /*[k*/try { return a[5]; } catch (IndexOutOfRangeException) when (a.Length > 0) { return -2; } finally { Log("fin"); }/*]k*/ }
    static int F12(int n) { try { /*[l*/if (n == 0) return 1; return 2;/*]l*/ } finally { Log("f12"); } }
    static int F13(int n) { { /*[m*/if (n == 0) return 1; return 2;/*]m*/ } }
    static int F14(int n) { if (n == 0) return 1; /*[n*/return 2;/*]n*/ }
    static int F15(int n) { /*[o*/{ if (n == 0) return 1; } { return 2; }/*]o*/ }
    static int F16(int n) { const int K = 3; /*[q*/if (n == K) return K; return n;/*]q*/ }
    static byte F17(int n) { const int K = 3; /*[r*/if (n == K) return K; return 1;/*]r*/ }
    static int F18(int n) { /*[s*/if (n == 0) return 1; return After();/*]s*/ int After() => 5; }
    static void F19(List<int> l) { /*[t*/foreach (var v in l) { if (v == 2) return; Log(v); }/*]t*/ }
    static void F20(out int o) { o = 1; /*[u*/while (true) { Log(o); return; }/*]u*/ }
    static ReadOnlyMemory<char> F21(string s) { /*[v*/if (s == "") return default; return s.AsMemory(1);/*]v*/ }
    static nint F22(int n) { /*[w*/if (n == 0) return 1; return n;/*]w*/ }
    static void F23(ref int n) { /*[x*/if (n == 0) return; n = 3;/*]x*/ }
    static string F24(string? s) { /*[y*/if (s == null) return "n"; return s;/*]y*/ }
    static (int, long) F25(int n) { /*[z*/if (n == 0) return (n, n); return (1, 'a');/*]z*/ }
    static IFormattable F26(int n) { /*[aa*/if (n == 0) return $"a{n}"; return n;/*]aa*/ }
    static int Main()
    {
        Log(F1(0)); Log(F1(3)); Log(F2(1)); Log(F3(0)); Log(F3(1)); Log(F4(0)); Log(F4(1)); Log(F5(0)); Log(F5(1)); Log(F6(cell)); Log(F6(0));
        Log(F7(0)); Log(F7(5)); Log(F8(4)); Log(F9(5)); var f = F10(3); f(); Log(f()); Log(F11([1])); Log(F12(0)); Log(F13(1)); Log(F14(1)); Log(F15(1));
        Log(F16(3)); Log(F17(3)); Log(F18(1)); F19([1, 2, 3]); F20(out var o); Log(o); Log(F21("abc").ToString()); Log(F22(3)); var n = 1; F23(ref n); Log(n); Log(F24(null) + F24("q"));
        Log(F25(2)); Log(F26(0).GetType()); var p = new Prim(4); Log(p.Next(true)); Log(p.Next(false)); Log(p.Seed); var t = new Pt { X = 1 }; Log(t.Go(false)); Log(t.Go(true)); Log(t.Ro());
        Console.WriteLine(string.Join(",", log));
        /*[ab*/if (log.Count > 5) return 7; return 0;/*]ab*/
    }
}
