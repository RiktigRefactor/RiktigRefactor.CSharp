// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK a2 Extracted --allow-delegate-identity-changes
// ATTACK b2 Extracted --allow-delegate-identity-changes
// ATTACK c2 Extracted --allow-delegate-identity-changes
// ATTACK d2 Extracted --allow-delegate-identity-changes
// ATTACK e2 Extracted --allow-delegate-identity-changes
// ATTACK f2 Extracted --allow-delegate-identity-changes
using System;
using System.Collections.Generic;
class P
{
    int f = 1;
    event Action? Ev;
    List<Action> list = new();
    HashSet<Action> set = new();
    Dictionary<Action, int> dict = new();
    void H() { }
    void A() { /*[a*/Ev += () => Console.WriteLine(f);/*]a*/ }
    void B() { /*[b*/list.Add(() => Console.WriteLine(f));/*]b*/ }
    void C() { /*[c*/set.Add(() => f++);/*]c*/ }
    void D() { /*[d*/dict[() => f++] = 1;/*]d*/ }
    void E() { /*[e*/void L() { Console.WriteLine(f); } Ev -= L;/*]e*/ }
    void F() { /*[f*/Ev = (Action?)Delegate.Combine(Ev, new Action(() => f++));/*]f*/ }
    void A2() { /*[a2*/Ev += () => Console.WriteLine(f);/*]a2*/ }
    void B2() { /*[b2*/list.Add(() => Console.WriteLine(f));/*]b2*/ }
    void C2() { /*[c2*/set.Add(() => f++);/*]c2*/ }
    void D2() { /*[d2*/dict[() => f++] = 1;/*]d2*/ }
    void E2() { /*[e2*/void L() { Console.WriteLine(f); } Ev -= L;/*]e2*/ }
    void F2() { /*[f2*/Ev = (Action?)Delegate.Combine(Ev, new Action(() => f++));/*]f2*/ }
    static void Main()
    {
        var p = new P();
        p.A(); p.A(); p.A2(); p.A2(); p.E(); p.E2(); p.F(); p.F(); p.F2(); p.F2();
        Console.WriteLine(p.Ev!.GetInvocationList().Length);
        var inv = p.Ev.GetInvocationList();
        Console.WriteLine(inv[0].Equals(inv[1]) + " " + inv[1].Equals(inv[2]));
        p.B(); p.B(); p.B2(); p.B2();
        Console.WriteLine(p.list[0] == p.list[1]); Console.WriteLine(p.list[2] == p.list[3]);
        p.C(); p.C(); p.C2(); p.C2(); Console.WriteLine(p.set.Count);
        p.D(); p.D(); p.D2(); p.D2(); Console.WriteLine(p.dict.Count);
    }
}
