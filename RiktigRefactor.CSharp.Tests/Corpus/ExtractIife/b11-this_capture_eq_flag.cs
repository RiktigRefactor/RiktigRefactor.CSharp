// ATTACK a - --allow-delegate-identity-changes
// ATTACK b - --allow-delegate-identity-changes
// ATTACK c - --allow-delegate-identity-changes
// ATTACK f - --allow-delegate-identity-changes
// ATTACK i - --allow-delegate-identity-changes
// ATTACK u - --allow-delegate-identity-changes
// ATTACK v - --allow-delegate-identity-changes
// ATTACK w - --allow-delegate-identity-changes
class P {
    int x = 1;
    static List<Action> acts = new(); static HashSet<Action> set = new(); static event Action? Ev;
    static void Reg(Action a) => acts.Add(a);
    void Handle() { }
    void A() { /*[a*/Reg(() => Handle());/*]a*/ }
    void B() { /*[b*/set.Add(() => Handle());/*]b*/ }
    void C() { /*[c*/Ev += () => Handle();/*]c*/ }
    void F() { /*[f*/void L() => Handle(); Reg(L);/*]f*/ }
    void I() { var r = /*[i*/Wrap(() => Handle())/*]i*/; acts.Add(r); }
    void U() { /*[u*/new List<int> { 1 }.ForEach(v => Handle()); Reg(() => Handle());/*]u*/ }
    void V() { /*[v*/Reg(() => Console.Write(""));/*]v*/ }
    void W() { int k = 0; /*[w*/Reg(() => Console.Write(k));/*]w*/ }
    static Action Wrap(Action a) => a;
    static void Pair(string n) { Console.WriteLine(n + " " + (acts[^1] == acts[^2])); }
    static void Main() {
        var p = new P();
        p.A(); p.A(); Pair("A");
        p.B(); p.B(); Console.WriteLine(set.Count);
        p.C(); p.C(); var inv = Ev!.GetInvocationList(); Console.WriteLine(inv[0] == inv[1]);
        p.F(); p.F(); Pair("F");
        p.I(); p.I(); Pair("I");
        p.U(); p.U(); Pair("U");
        p.V(); p.V(); Pair("V");
        p.W(); p.W(); Pair("W");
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
