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
// ATTACK p -
// ATTACK r -
// ATTACK s -
// ATTACK t -
// ATTACK u -
// ATTACK v -
// ATTACK w -
// ATTACK x -
// ATTACK y -
using System.Collections;
struct Q {
    public int x;
    public Q Select(Func<int, int> f) { x++; return this; }
    public Q Where(Func<int, bool> f) { x++; return this; }
    public IEnumerator<int> GetEnumerator() { x++; yield return 1; }
    public override string ToString() => "Q" + (x++);
    public int Length => x++;
    public int this[int i] => x++;
    public Q Slice(int a, int b) { x++; return this; }
    public void Deconstruct(out int a, out int b) { a = x++; b = 0; }
    public void Add(int v) { x += v; }
    public static implicit operator int(Q q) => q.x;
    public static bool operator true(Q q) => true; public static bool operator false(Q q) => false;
    public System.Runtime.CompilerServices.TaskAwaiter<int> GetAwaiter() { x++; return Task.FromResult(1).GetAwaiter(); }
}
struct Coll : IEnumerable<int> { public int x; public void Add(int v) { x += v; } public IEnumerator<int> GetEnumerator() { yield break; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
class Holder { public Coll C; public Q Qp { get; set; } }
class P {
    static void Main() {
        var s = new Q();
        /*[a*/var q = from v in s select v;/*]a*/ Console.WriteLine(s.x);
        /*[b*/var q2 = from v in s where v > 0 select v + 1;/*]b*/ Console.WriteLine(s.x);
        /*[c*/int[] arr = [.. s];/*]c*/ Console.WriteLine(s.x);
        var r1 = /*[d*/"a" + s/*]d*/; Console.WriteLine(s.x);
        var r2 = /*[e*/s[^1]/*]e*/; Console.WriteLine(s.x);
        var r3 = /*[f*/s[0..1]/*]f*/; Console.WriteLine(s.x);
        var r4 = /*[g*/s is (0, 0)/*]g*/; Console.WriteLine(s.x);
        var r5 = /*[h*/s + 1/*]h*/; Console.WriteLine(s.x);
        var r6 = /*[i*/s ? 1 : 2/*]i*/; Console.WriteLine(s.x);
        string str = "z";
        /*[j*/str += s;/*]j*/ Console.WriteLine(s.x);
        var r7 = /*[k*/string.Concat(s, "a")/*]k*/; Console.WriteLine(s.x);
        var r8 = /*[l*/s.ToString() + s.x/*]l*/; Console.WriteLine(s.x);
        var r9 = /*[m*/(s, 1) is ((0, 0), 1)/*]m*/; Console.WriteLine(s.x);
        var r10 = /*[n*/new Holder { C = { 1, 2 } }.C.x/*]n*/; Console.WriteLine(r10);
        var c = new Coll();
        /*[o*/c.Add(5);/*]o*/ Console.WriteLine(c.x);
        var r11 = /*[p*/new[] { 1 }.Select(v => v + s.x).First()/*]p*/; Console.WriteLine(r11);
        var r12 = /*[r*/s switch { (0, 0) => 1, _ => 2 }/*]r*/; Console.WriteLine(s.x);
        var r13 = /*[s*/s is [1]/*]s*/; Console.WriteLine(s.x);
        var r14 = /*[t*/Task.Run(async () => await new Q()).Result/*]t*/; Console.WriteLine(r14);
        var r15 = /*[u*/string.Join(",", [.. s, 5])/*]u*/; Console.WriteLine(s.x);
        var r16 = /*[v*/$"{s.x}{s}{s.x}"/*]v*/; Console.WriteLine(r16 + s.x);
        var r17 = /*[w*/s.Equals(s)/*]w*/; Console.WriteLine(s.x);
        object o = /*[x*/(object)s/*]x*/; Console.WriteLine(s.x);
        var r18 = /*[y*/("a" + s + "b").Length/*]y*/; Console.WriteLine(s.x);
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
