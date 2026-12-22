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
// ATTACK u -
// ATTACK v -
// ATTACK w -
// ATTACK x -
// ATTACK y -
// ATTACK z -
// ATTACK aa -
interface IInc { void Inc(); int Val { get; } }
struct S : IInc { public int x; public void Inc() => x++; public int Val => x++; public int this[int i] => x++; public override string ToString() => "S" + (x++);
    public IEnumerator<int> GetEnumerator() { x++; yield break; } public void Deconstruct(out int a, out int b) { a = x++; b = 0; } public int Length => x++; }
class G<T> where T : IInc, new() {
    readonly T tf = new();
    static readonly T stf = new();
    public G() {
        /*[a*/tf.Inc();/*]a*/ Console.WriteLine(tf.Val);
        var v = /*[b*/tf.Val/*]b*/; Console.WriteLine(tf.Val);
        var w = /*[c*/tf.ToString()/*]c*/; Console.WriteLine(tf.Val);
    }
    static G() { /*[d*/stf.Inc();/*]d*/ Console.WriteLine(stf.Val); var q = /*[e*/stf.Val/*]e*/; Console.WriteLine(stf.Val); }
}
class C {
    readonly S f; readonly S[] arr = new S[1]; readonly (S a, int b) tup;
    static readonly S sf;
    public C(C? other) {
        var v1 = /*[f*/f.Val/*]f*/; Console.WriteLine(f.x);
        var v2 = /*[g*/f[0]/*]g*/; Console.WriteLine(f.x);
        var v3 = /*[h*/f.ToString()/*]h*/; Console.WriteLine(f.x);
        var v4 = /*[i*/f is { Val: 100 }/*]i*/; Console.WriteLine(f.x);
        /*[j*/foreach (var z in f) { }/*]j*/ Console.WriteLine(f.x);
        /*[k*/var (p, q) = f;/*]k*/ Console.WriteLine(f.x);
        var v5 = /*[l*/"a" + f/*]l*/; Console.WriteLine(f.x);
        var v6 = /*[m*/f is [..]/*]m*/; Console.WriteLine(f.x);
        var v7 = /*[n*/tup.a.Val/*]n*/; Console.WriteLine(tup.a.x);
        var v8 = /*[o*/arr[0].Val/*]o*/; Console.WriteLine(arr[0].x);
        var v9 = /*[p*/this.f.Val + f.x/*]p*/; Console.WriteLine(f.x);
        var v10 = /*[q*/$"{f.Val}{f}"/*]q*/; Console.WriteLine(f.x);
        var v11 = /*[r*/f switch { { Val: 100 } => 1, _ => 2 }/*]r*/; Console.WriteLine(f.x);
        var v12 = /*[s*/f.Equals(null)/*]s*/; Console.WriteLine(f.x);
        var v13 = /*[t*/f.x + 1/*]t*/; Console.WriteLine(v13);
        if (other != null) { var v14 = /*[u*/other.f.Val/*]u*/; Console.WriteLine(other.f.x); }
        var v15 = /*[v*/f[^1]/*]v*/; Console.WriteLine(f.x);
        var v16 = /*[w*/(f, 1) is ((_, _), 1)/*]w*/; Console.WriteLine(f.x);
        var v17 = /*[x*/f.GetHashCode() * 0 + f.x/*]x*/; Console.WriteLine(f.x);
    }
    static C() { var v = /*[y*/sf.Val/*]y*/; Console.WriteLine(sf.x); var w = /*[z*/"a" + sf/*]z*/; Console.WriteLine(sf.x); }
    public S IP { get; init; }
    public int Init2 { init { var v = /*[aa*/f.Val/*]aa*/; Console.WriteLine(f.x + value); } }
}
class P { static void Main() { new G<S>(); var c = new C(null) { Init2 = 1 }; new C(c); } }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
