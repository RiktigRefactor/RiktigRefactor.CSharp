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
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Row = System.Collections.Generic.Dictionary<string, int?>;
class Base { public virtual object Make(int n) => n; }
class Derived : Base, IComparable<Derived>, IEnumerable<int>
{
    int size;
    enum Mode { Off, On }
    record struct Point(int X, int Y);
    public override string Make(int n) { /*[a*/if (n == 0) return "zero"; return n.ToString();/*]a*/ }
    int IComparable<Derived>.CompareTo(Derived? other) { /*[b*/if (other is null) return 1; return size - other.size;/*]b*/ }
    public int this[int i] { get { /*[c*/if (i < 0) return -1; return size * i;/*]c*/ } set { /*[d*/if (i < 0) return; size = value;/*]d*/ } }
    public static Derived operator +(Derived l, int r) { /*[e*/if (r == 0) return l; return new Derived { size = l.size + r };/*]e*/ }
    public static explicit operator int(Derived d) { /*[f*/if (d.size > 100) return 100; return d.size;/*]f*/ }
    static Mode Toggle(Mode m) { /*[g*/if (m == Mode.On) return 0; return Mode.On;/*]g*/ }
    static Point? Move(int n) { /*[h*/if (n < 0) return null; return new(n, n);/*]h*/ }
    static dynamic Dyn(bool b) { /*[i*/if (b) return 1; return "x";/*]i*/ }
    static Row Rows(bool b) { /*[j*/if (b) return []; return new() { ["a"] = 1 };/*]j*/ }
    static List<long> Nums(int n) { /*[k*/if (n == 0) return []; return [n, 2];/*]k*/ }
    static byte Small(bool b) { /*[l*/if (b) return 200; return (byte)3;/*]l*/ }
    [return: MaybeNull] static T First<T>(IList<T> items) where T : notnull { /*[m*/if (items.Count == 0) return default; return items[0];/*]m*/ }
    static Task<int> Direct(bool b) { /*[n*/if (b) throw new ArgumentException("sync"); return Task.FromResult(1);/*]n*/ }
    static async Task<Task<int>> Twice(bool b) { await Task.Yield(); /*[o*/if (b) return Task.FromResult(1); return Direct(b);/*]o*/ }
    static async ValueTask<(int a, string? b)> Pair(int n) { await Task.Yield(); /*[q*/if (n == 0) return (0, null); return (n, "b");/*]q*/ }
    static async void Fire(bool b) { /*[r*/if (b) return; Console.WriteLine("fired");/*]r*/ await Task.CompletedTask; }
    static async void Fire2(bool b) { await Task.CompletedTask; /*[s*/if (b) return; Console.WriteLine("fired");/*]s*/ }
    public IEnumerator<int> GetEnumerator() { /*[t*/if (size == 0) return new List<int>().GetEnumerator(); return new List<int> { size }.GetEnumerator();/*]t*/ }
    IEnumerator IEnumerable.GetEnumerator() { /*[u*/return GetEnumerator();/*]u*/ }
    static decimal Sw(object o) { /*[v*/switch (o) { case int i: return i; case string { Length: > 1 } s: return s.Length; default: return -1; }/*]v*/ }
    static int Loop(int n) { again: n++; if (n < 5) goto again; /*[w*/if (n == 5) return n; return -n;/*]w*/ }
    static int Loop2(int n) { /*[x*/again: n++; if (n < 5) goto again; return n;/*]x*/ }
    static int Tern(int? n) { /*[y*/if (n is not { } v) return 0; return v > 2 ? v : 'a';/*]y*/ }
    static float Prec(double d) { /*[z*/return (float)d / 3;/*]z*/ }
    static object Same(object o) { /*[aa*/lock (o) { if (o is string) return o; } return new[] { o };/*]aa*/ }
    static async Task Main()
    {
        var d = new Derived { size = 3 };
        Console.WriteLine(d.Make(0) + ((Base)d).Make(4) + ((IComparable<Derived>)d).CompareTo(null) + d[-1] + d[2]);
        d[-1] = 9; d[1] = 7;
        Console.WriteLine((int)(d + 1) + " " + ReferenceEquals(d + 0, d) + Toggle(Mode.On) + Toggle(Mode.Off) + Move(-1) + Move(2));
        Console.WriteLine(((object)Dyn(true)).GetType() + "" + Dyn(false) + Rows(true).Count + Rows(false)["a"] + Nums(0).Count + Nums(4)[1] + Small(true) + Small(false));
        Console.WriteLine(First(new List<string>()) is null ? "null" : "x");
        try { Direct(true); } catch (ArgumentException e) { Console.WriteLine(e.Message); }
        Console.WriteLine(await await Twice(true) + (await Pair(0)).b + (await Pair(3)).a);
        Fire(true); Fire(false); Fire2(true); Fire2(false);
        foreach (var i in d) Console.WriteLine(i);
        Console.WriteLine(Sw(3) + Sw("ab") + Sw(2.0) + Loop(1) + Loop(7) + Loop2(0) + Tern(null) + Tern(1) + Tern(9));
        Console.WriteLine(Prec(0.1).ToString("R") + Same("s") + Same(1).GetType());
    }
}
