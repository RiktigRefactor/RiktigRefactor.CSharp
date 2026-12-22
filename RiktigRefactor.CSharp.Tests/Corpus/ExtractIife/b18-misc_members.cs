// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
// ATTACK o -
// ATTACK p -
// ATTACK q -
// ATTACK r -
// ATTACK s -
// ATTACK t -
// ATTACK u -
// ATTACK v -
// ATTACK w -
// ATTACK x -
class V2 { public int x;
    public static V2 operator +(V2 a, V2 b) { var r = /*[a*/a.x + b.x/*]a*/; return new V2 { x = r }; }
    public static implicit operator int(V2 v) => /*[b*/v.x * 2/*]b*/;
    ~V2() { var q = /*[c*/x + 1/*]c*/; }
    public int this[int i] { get => /*[d*/x + i/*]d*/; set { /*[e*/x = value + i;/*]e*/ } }
    public event Action Ev { add { /*[f*/x += value == null ? 0 : 1;/*]f*/ } remove { /*[g*/x--;/*]g*/ } }
    public V2() { /*[h*/x = 3; Console.WriteLine(x);/*]h*/ }
    public V2(int a) : this() { /*[i*/x += a;/*]i*/ }
    public override string ToString() => /*[j*/"V" + x + base.GetHashCode() * 0/*]j*/;
    public string T2() => /*[k*/"V" + x/*]k*/;
    static V2() { /*[l*/Console.WriteLine("cctor");/*]l*/ }
    public int Gen<T>(T t) where T : notnull { return /*[m*/t.GetHashCode() * 0 + x + typeof(T).Name.Length/*]m*/; }
    public async Task<int> As() { int a = /*[n*/x + 1/*]n*/; await Task.Yield(); /*[o*/a += x;/*]o*/ return a; }
    public IEnumerable<int> It() { int a = /*[p*/x + 1/*]p*/; yield return a; /*[q*/a += x;/*]q*/ yield return a; }
    public int Lf() { int Inner(int k) { return /*[r*/k + x/*]r*/; } static int SInner(int k) { var z = /*[s*/k * 2/*]s*/; return z; } return Inner(1) + SInner(2); }
    public int Lam() { Func<int, int> f = k => /*[t*/k + x/*]t*/; Func<int, int> g = static k => /*[u*/k + 1/*]u*/; return f(1) + g(1); }
    public int Lk() { var l = new Lock(); int r = 0; /*[v*/lock (l) { r = x; }/*]v*/ lock (l) { /*[w*/r += x;/*]w*/ } return r; }
    public int Sp() { int a = 2; /*[x*/Span<int> sp = [a, a]; a = sp[0] + sp.Length;/*]x*/ return a; }
}
class P { static void Main() { var v = new V2(1); var w = v + v; int n = w; w[1] = 2; w.Ev += () => { }; w.Ev -= () => { };
    Console.WriteLine(n + " " + w[0] + " " + w + w.T2() + w.Gen("s") + " " + w.As().Result + " " + string.Join(",", w.It()) + " " + w.Lf() + " " + w.Lam() + " " + w.Lk() + " " + w.Sp()); } }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
