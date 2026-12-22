// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
struct S : IDisposable
{
    public int x;
    public void Inc() => x++;
    public void Dispose() => Console.WriteLine("dispose " + x);
}
struct AS : IAsyncDisposable
{
    public int x;
    public void Inc() => x++;
    public ValueTask DisposeAsync() { Console.WriteLine("dispose async " + x); return default; }
}
class P
{
    static void G<T>(T t) where T : struct, IDisposable { using (var u = t) { /*[e*/Console.WriteLine(u.ToString());/*]e*/ } }
    static async Task A()
    {
        await using (var u = new AS()) { /*[d*/u.Inc();/*]d*/ }
    }
    static void Main()
    {
        using (var u = new S()) { /*[a*/u.Inc();/*]a*/ }
        { using var v = new S(); /*[b*/v.Inc();/*]b*/ }
        using (S u = new S(), w = new S()) { /*[c*/w.Inc();/*]c*/ }
        A().Wait();
        G(new S());
        var list = new List<int> { 1, 2, 3 };
        using (var e = list.GetEnumerator()) { /*[f*/e.MoveNext();/*]f*/ Console.WriteLine(e.Current); }
        using (var u = new S()) { /*[g*/u.Inc(); Console.WriteLine(u.x);/*]g*/ u.Inc(); }
    }
}
