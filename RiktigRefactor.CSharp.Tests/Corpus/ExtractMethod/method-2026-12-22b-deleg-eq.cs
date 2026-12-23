// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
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
    void A2() { Ev += () => Console.WriteLine(f); }
    void B2() { list.Add(() => Console.WriteLine(f)); }
    void C2() { set.Add(() => f++); }
    void D2() { dict[() => f++] = 1; }
    void E2() { void L() { Console.WriteLine(f); } Ev -= L; }
    void F2() { Ev = (Action?)Delegate.Combine(Ev, new Action(() => f++)); }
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
