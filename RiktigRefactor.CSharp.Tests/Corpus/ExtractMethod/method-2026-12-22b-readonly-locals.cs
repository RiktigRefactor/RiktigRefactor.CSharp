// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
using System;
using System.Collections.Generic;
struct S : IDisposable
{
    public int x;
    public void Inc() => x++;
    public int P => x++;
    public void Dispose() => Console.WriteLine("dispose " + x);
}
class P
{
    static void Main()
    {
        var arr = new S[2];
        foreach (var s in arr) { /*[a*/s.Inc(); Console.WriteLine(s.x);/*]a*/ }
        foreach (var s in arr) { Console.WriteLine(/*[b*/s.P + s.P/*]b*/); }
        using (var u = new S()) { /*[c*/u.Inc(); Console.WriteLine(u.x);/*]c*/ }
        { using var v = new S(); /*[d*/v.Inc(); Console.WriteLine(v.x);/*]d*/ }
        foreach (var (k, v) in new Dictionary<int, S> { [1] = default }) { /*[e*/v.Inc(); Console.WriteLine(v.x + k);/*]e*/ }
        object o = new S();
        if (o is S ps) { /*[f*/ps.Inc(); Console.WriteLine(ps.x);/*]f*/ }
    }
}
