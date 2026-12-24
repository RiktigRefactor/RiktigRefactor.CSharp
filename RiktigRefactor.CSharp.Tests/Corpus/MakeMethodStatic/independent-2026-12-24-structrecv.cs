// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
struct S
{
    public int F;
    public int /*@a*/Inc() => ++F;
    public readonly int /*@b*/Get() => F;
    public int /*@c*/Reset() { this = new S { F = 50 }; return F; }
    public int /*@d*/Via() { ref S me = ref this; me.F += 5; return F; }
}
class P
{
    static S sf;
    static readonly S ro = new S { F = 10 };
    S inst;
    static S Make() => new S { F = 100 };
    static S[] arr = new S[1];
    static void Main()
    {
        var s = new S();
        Console.WriteLine(s.Inc() + s.Inc() + " " + s.F);
        Console.WriteLine(sf.Inc() + " " + sf.F + " " + ro.Inc() + ro.F + " " + Make().Inc() + " " + arr[0].Inc() + arr[0].F);
        var p = new P();
        Console.WriteLine(p.inst.Inc() + " " + p.inst.F + " " + s.Get() + ro.Get());
        Console.WriteLine(s.Reset() + " " + s.F + " " + s.Via() + " " + s.F);
        S? n = s;
        Console.WriteLine(n?.Inc() + " " + n.Value.F);
        var t = (s, 1);
        Console.WriteLine(t.Item1.Inc() + " " + t.Item1.F);
        foreach (var q in new[] { s }) Console.WriteLine(q.Get());
        using (var e = new System.Collections.Generic.List<S> { s }.GetEnumerator()) { e.MoveNext(); Console.WriteLine(e.Current.Inc()); }
    }
}
