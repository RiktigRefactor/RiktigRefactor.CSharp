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
using System.Collections.Concurrent;
class P {
    int x = 1;
    void Handle() { }
    static List<Delegate> seen = new();
    IEnumerable<Action> ie = Enumerable.Empty<Action>();
    void A() { /*[a*/Task.Run(() => Handle()).Wait();/*]a*/ }
    void B() { /*[b*/Array.ForEach(new[] { 1 }, v => Handle());/*]b*/ }
    void C() { /*[c*/new List<int> { 1 }.Find(v => v == x);/*]c*/ }
    void D() { /*[d*/new List<int> { 2, 1 }.Sort((p, q) => p - q + x - x);/*]d*/ }
    void E() { /*[e*/Parallel.For(0, 1, i => Handle());/*]e*/ }
    void F() { /*[f*/new ConcurrentDictionary<int, int>().GetOrAdd(1, k => k + x);/*]f*/ }
    void G() { /*[g*/ie = ie.AsParallel().Select(a => a).AsSequential().Append(() => Handle()).ToList();/*]g*/ }
    void H() { /*[h*/ie = ie.ToList().Append(() => Handle()).ToList();/*]h*/ }
    void I() { /*[i*/ie = (from a in ie select a).Prepend(() => Handle()).ToArray();/*]i*/ }
    void J() { /*[j*/var d = ie.FirstOrDefault(() => Handle()); seen.Add(d);/*]j*/ }
    void K() { /*[k*/seen.Add(Enumerable.Repeat<Action>(() => Handle(), 1).First());/*]k*/ }
    void L() { var r = /*[l*/ie.Append(() => Handle()).ToList()/*]l*/; ie = r; }
    void M() { /*[m*/seen.Add(new[] { 1 }.Select(v => v + x).GetType().GetField("_selector", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance) == null ? null! : (Action)Handle);/*]m*/ }
    void N() { /*[n*/var q = new[] { 1 }.Where(v => v > x - 5); var q2 = new[] { 1 }.Where(v => v > x - 5); Console.WriteLine(q.Count() + q2.Count());/*]n*/ }
    void O() { /*[o*/ie = ie.Concat(new[] { 1 }.Select<int, Action>(v => Handle));/*]o*/ }
    void Q() { /*[q*/ie = ie.Union(Enumerable.Repeat<Action>(() => Handle(), 1)).ToList();/*]q*/ }
    void R() { /*[r*/ie = ie.Except(Enumerable.Repeat<Action>(() => Handle(), 1)).Append(() => Handle()).ToList();/*]r*/ }
    void S() { /*[s*/lookup[1] = lookup.Values.Append(() => x).First();/*]s*/ }
    Dictionary<int, Func<int>> lookup = new();
    static void Main() {
        var p = new P(); p.A(); p.B(); p.C(); p.D(); p.E(); p.F();
        p.G(); p.G(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.H(); p.H(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.I(); p.I(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.J(); p.J(); Console.WriteLine(seen[0].Equals(seen[1]));
        p.K(); p.K(); Console.WriteLine(seen[2].Equals(seen[3]));
        p.L(); p.L(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.N();
        p.O(); p.O(); Console.WriteLine(p.ie.Distinct().Count()); p.ie = Enumerable.Empty<Action>();
        p.Q(); p.Q(); Console.WriteLine(p.ie.Count()); p.ie = Enumerable.Empty<Action>();
        p.R(); p.R(); Console.WriteLine(p.ie.Count());
        p.S(); p.S(); Console.WriteLine(p.lookup.Count);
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
