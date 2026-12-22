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
// ATTACK q -
// ATTACK r -
// ATTACK s -
// ATTACK t -
using System.Collections.Specialized;
struct In { public int x; public void Inc() => x++; }
struct S {
    public int x; public In inner; public int[] arr;
    public void Inc() => x++;
    public int Prop { get => x++; set => x = value; }
    public int this[int i] { get => x++; set => x = value; }
    public override string ToString() => "S" + (x++);
    public void Deconstruct(out int a, out int b) { a = x++; b = 0; }
    public IEnumerator<int> GetEnumerator() { x++; yield return 1; }
    public int Length => x++;
    public event Action Ev { add { x++; } remove { x--; } }
}
static class Ext { public static void RInc(this ref S s) => s.x++; public static void RI(this ref int i) => i++; }
class P {
    static void Main() {
        var s = new S(); 
        var v1 = /*[a*/s.Prop/*]a*/; Console.WriteLine(s.x);
        var v2 = /*[b*/s[0]/*]b*/; Console.WriteLine(s.x);
        var v3 = /*[c*/s.ToString()/*]c*/; Console.WriteLine(s.x);
        /*[d*/var (p, q) = s;/*]d*/ Console.WriteLine(s.x);
        /*[e*/foreach (var z in s) { }/*]e*/ Console.WriteLine(s.x);
        var v4 = /*[f*/s is { Prop: 100 }/*]f*/; Console.WriteLine(s.x);
        /*[g*/s.inner.Inc();/*]g*/ Console.WriteLine(s.inner.x);
        /*[h*/s.RInc();/*]h*/ Console.WriteLine(s.x);
        /*[i*/s.Ev += null;/*]i*/ Console.WriteLine(s.x);
        var v5 = /*[j*/s is [1, ..]/*]j*/; Console.WriteLine(s.x);
        var t = (new In(), 1);
        /*[k*/t.Item1.Inc();/*]k*/ Console.WriteLine(t.Item1.x);
        var e = new List<int> { 1, 2, 3 }.GetEnumerator();
        /*[l*/e.MoveNext();/*]l*/ Console.WriteLine(e.Current);
        var b = /*[m*/e.MoveNext()/*]m*/; Console.WriteLine(e.Current);
        var bv = new BitVector32(0);
        /*[n*/bv[4] = true;/*]n*/ Console.WriteLine(bv.Data);
        int n = 0;
        /*[o*/n.RI();/*]o*/ Console.WriteLine(n);
        var v6 = /*[p*/s switch { { Prop: 100 } => 1, _ => 2 }/*]p*/; Console.WriteLine(s.x);
        var v7 = /*[q*/$"{s}"/*]q*/; Console.WriteLine(s.x);
        var v8 = /*[r*/s.Equals(null)/*]r*/; Console.WriteLine(s.x);
        var sw = new SpinWait();
        /*[s*/sw.SpinOnce();/*]s*/ Console.WriteLine(sw.Count);
        var v9 = /*[t*/(s.Prop, s.x)/*]t*/; Console.WriteLine(s.x);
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
