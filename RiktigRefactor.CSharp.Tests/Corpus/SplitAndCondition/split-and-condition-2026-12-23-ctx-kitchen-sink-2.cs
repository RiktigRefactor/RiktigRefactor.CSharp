// ATTACK a -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
class Node { public Node? Next; public int V; public List<int> L = new(); public int this[int i] { get => L[i]; set => L[i] = value; } public event Action? E; public void Fire() => E?.Invoke(); }
static class KS
{
    public static async Task Run(bool p, bool q, int m)
    {
        var n = new Node { V = m, Next = p ? new Node { V = 9, L = { 1, 2 } } : null };
        /*@a*/if (n.Next is { V: var v, L: [var h, ..] } nx && await Task.FromResult(q) && nx.L.Count == 2)
        {
            await Task.Yield();
            nx[0] = v + h;
            nx.E += () => Console.WriteLine("ev");
            nx.Fire();
            n.Next?.Next = new Node();
            Func<int, int> sq = static z => z * z;
            var qy = from i in nx.L where i > 1 orderby i descending select sq(i);
            Console.WriteLine(string.Join(",", qy));
            await foreach (var z in Gen()) Console.WriteLine(z);
            int loc(int a) => a + 1;
            Console.WriteLine(loc(2) + (nx.Next != null ? 1 : 0));
            var t = (a: 1, b: "x"); t.a++; (t.a, t.b) = (t.a + 1, t.b + "y"); Console.WriteLine(t);
            label: if (t.a++ < 5) goto label;
            Console.WriteLine(t.a is > 3 and < 9 or 100);
            throw new InvalidOperationException("done" + m);
        }
        Console.WriteLine("no");
    }
    static async IAsyncEnumerable<int> Gen() { yield return 1; await Task.Yield(); yield return 2; }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            try { KS.Run(p, q, m).GetAwaiter().GetResult(); } catch (Exception e) { Console.WriteLine(e.Message); }
        }
    }
}
