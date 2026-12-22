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
class MyColl { public List<Delegate> seen = new(); public MyColl Select(Func<int, int> f) { seen.Add(f); return this; } public MyColl Where(Func<int, bool> f) { seen.Add(f); return this; } }
static class MyExt { public static List<Delegate> seen = new(); public static IEnumerable<int> Select(this string s, Func<char, int> f) { seen.Add(f); yield break; } }
class P {
    int x = 1;
    void Handle() { }
    IEnumerable<Action> ie = Enumerable.Empty<Action>();
    MyColl mc = new();
    void A() { /*[a*/ie = ie.Append(() => Handle());/*]a*/ }
    void B() { /*[b*/ie = ie.Concat(Enumerable.Repeat<Action>(() => Handle(), 1));/*]b*/ }
    void C() { /*[c*/ie = ie.Prepend(() => Handle()).ToList();/*]c*/ }
    void D() { /*[d*/mc.Select(v => v + x);/*]d*/ }
    void E() { /*[e*/"abc".Select(c => c + x).ToList();/*]e*/ }
    void F() { /*[f*/_ = (from v in mc where v > x select v);/*]f*/ }
    bool G() { bool r; /*[g*/r = ie.Contains(() => Handle());/*]g*/ return r; }
    void H() { /*[h*/ie = ie.Union(new Action[] { () => Handle() });/*]h*/ }
    void I() { /*[i*/ie = ie.DefaultIfEmpty(() => Handle()).ToList();/*]i*/ }
    void J() { /*[j*/ie = new[] { 1 }.Select<int, Action>(v => () => Handle()).Concat(ie).ToList();/*]j*/ }
    void K() { /*[k*/ie = new[] { 1 }.Select(v => new Action(Handle)).Concat(ie).ToList();/*]k*/ }
    void L() { /*[l*/ie = ie.Append(Handle);/*]l*/ }
    void M() { /*[m*/ie = new[] { 1 }.Aggregate(ie, (acc, v) => acc.Append(() => Handle())).ToList();/*]m*/ }
    void N() { /*[n*/ie = new[] { this }.Select(p => (Action)p.Handle).Concat(ie).ToList();/*]n*/ }
    void O() { /*[o*/ie = new[] { 1 }.Select(v => (Action)(() => x++)).Concat(ie).ToList();/*]o*/ }
    static void Main() {
        var p = new P();
        p.A(); p.A(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.B(); p.B(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.C(); p.C(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.D(); p.D(); Console.WriteLine(p.mc.seen[0].Equals(p.mc.seen[1]));
        p.E(); p.E(); Console.WriteLine(MyExt.seen[0].Equals(MyExt.seen[1]));
        p.F(); p.F(); Console.WriteLine(p.mc.seen[^1].Equals(p.mc.seen[^2]));
        Console.WriteLine(p.G());
        p.H(); p.H(); Console.WriteLine(p.ie.Count()); p.ie = Enumerable.Empty<Action>();
        p.I(); p.I(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.J(); p.J(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.K(); p.K(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.L(); p.L(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.M(); p.M(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.N(); p.N(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.O(); p.O(); Console.WriteLine(p.ie.Distinct().Count());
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
