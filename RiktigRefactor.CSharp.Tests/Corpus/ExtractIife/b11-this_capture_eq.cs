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
// ATTACK q -
// ATTACK r -
// ATTACK s -
// ATTACK t -
// ATTACK u -
class P {
    int x = 1;
    static List<Action> acts = new(); static HashSet<Action> set = new(); static event Action? Ev; static Dictionary<int, Func<int>> d = new();
    static void Reg(Action a) => acts.Add(a);
    void Handle() { }
    void A() { /*[a*/Reg(() => Handle());/*]a*/ }
    void B() { /*[b*/set.Add(() => Handle());/*]b*/ }
    void C() { /*[c*/Ev += () => Handle();/*]c*/ }
    void D(int k) { /*[d*/d[k] = () => x;/*]d*/ }
    void E() { /*[e*/acts.Add(() => Handle());/*]e*/ }
    void F() { /*[f*/void L() => Handle(); Reg(L);/*]f*/ }
    void G() { /*[g*/Reg(() => { Action inner = () => Handle(); set.Add(inner); });/*]g*/ }
    IEnumerable<int> H() { IEnumerable<int> q; /*[h*/q = new[] { 1 }.Select(v => v + x);/*]h*/ return q; }
    void I() { var r = /*[i*/Wrap(() => Handle())/*]i*/; acts.Add(r); }
    void J() { /*[j*/var t = new Thread(() => Handle()); acts.Add(t.Start);/*]j*/ }
    void K() { /*[k*/Reg(Handle);/*]k*/ }
    void L2() { /*[l*/Reg(() => Console.Write(""));/*]l*/ }
    void M() { /*[m*/Reg(this.Handle); Reg(new Action(Handle)); Reg(() => Handle());/*]m*/ }
    void N() { /*[n*/acts.Add(delegate { Handle(); });/*]n*/ }
    void O() { /*[o*/acts.Add(async () => { await Task.Yield(); Handle(); });/*]o*/ }
    void Q() { /*[q*/Reg(() => _ = this);/*]q*/ }
    void R() { /*[r*/Reg(() => _ = nameof(x));/*]r*/ }
    void S() { /*[s*/Reg(() => ToString());/*]s*/ }
    void T() { /*[t*/Lazy<int> lz = new(() => x); acts.Add(() => _ = lz.Value);/*]t*/ }
    void U() { /*[u*/new List<int> { 1 }.ForEach(v => Handle()); Reg(() => Handle());/*]u*/ }
    static Action Wrap(Action a) => a;
    static void Pair(string n) { Console.WriteLine(n + " " + (acts[^1] == acts[^2])); }
    static void Main() {
        var p = new P();
        p.A(); p.A(); Pair("A");
        p.B(); p.B(); Console.WriteLine(set.Count);
        p.C(); p.C(); var inv = Ev!.GetInvocationList(); Console.WriteLine(inv[0] == inv[1]);
        p.D(1); p.D(2); Console.WriteLine(d[1] == d[2]);
        p.E(); p.E(); Pair("E");
        p.F(); p.F(); Pair("F");
        set.Clear(); p.G(); p.G(); acts[^1](); acts[^2](); Console.WriteLine(set.Count);
        Console.WriteLine(p.H().Sum());
        p.I(); p.I(); Pair("I");
        p.J(); p.J(); Pair("J");
        p.K(); p.K(); Pair("K");
        p.L2(); p.L2(); Pair("L");
        p.M(); p.M(); Console.WriteLine(acts[^1] == acts[^4]);
        p.N(); p.N(); Pair("N");
        p.O(); p.O(); Pair("O");
        p.Q(); p.Q(); Pair("Q");
        p.R(); p.R(); Pair("R");
        p.S(); p.S(); Pair("S");
        p.T(); p.T(); Pair("T");
        p.U(); p.U(); Pair("U");
    }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
