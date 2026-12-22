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
// ATTACK aa -
// ATTACK ab -
// ATTACK ac -
// ATTACK ad -
// ATTACK ae -
// ATTACK af -
// ATTACK x -
// ATTACK y -
// ATTACK z -
using System.ComponentModel;
[Description(/*[a*/"x" + "y"/*]a*/)]
enum E { A = /*[b*/1 + 2/*]b*/ }
class Bs { public Bs(int v) { Console.WriteLine(v); } }
class C : Bs {
    const int K = /*[c*/3 * 2/*]c*/;
    static int G(int v) => v;
    int f1 = /*[d*/G(1) + 1/*]d*/;
    static int f2 = /*[e*/G(2) + 1/*]e*/;
    int Pr { get; } = /*[f*/G(3) + 1/*]f*/;
    public C(int a) : base(/*[g*/a + G(1)/*]g*/) { }
    public C() : this(/*[h*/G(5) * 2/*]h*/) { }
    static void D(int v = /*[i*/1 + 1/*]i*/) { }
    void M() {
        const int L = /*[j*/5 + 5/*]j*/;
        var fn = (int v = /*[k*/2 + 2/*]k*/) => v;
        var t = typeof(/*[l*/int/*]l*/);
        switch (f1) { case 2 when /*[m*/G(f1) > 0/*]m*/: Console.WriteLine("w"); break; }
        var s = f1 switch { 2 when /*[n*/G(1) > 0/*]n*/ => 1, _ => 0 };
        Console.WriteLine(f1 + f2 + Pr + s);
        int[] arr = new int[/*[o*/G(3)/*]o*/]; Console.WriteLine(arr.Length);
        var x = arr[/*[p*/G(1)/*]p*/]; var y = arr[/*[q*/^1/*]q*/]; var z = arr[/*[r*/1../*]r*/]; Console.WriteLine(z.Length);
        var gg = /*[s*/sizeof(int) + default(int)/*]s*/;
        goto /*[t*/done/*]t*/; done: ;
        var u = /*[u*/checked(G(1) + 1)/*]u*/; var v2 = /*[v*/typeof(List<>).Name/*]v*/; var w = /*[w*/nameof(List<>)/*]w*/;
        Console.WriteLine(u + v2 + w);
        var aa = /*[aa*/new int[2, 2] { { 1, 2 }, { 3, G(4) } }/*]aa*/; Console.WriteLine(aa[1, 1]);
        var ab = /*[ab*/arr is [_, .. var rest] ? rest.Length : -1/*]ab*/; Console.WriteLine(ab);
        var ac = /*[ac*/arr?[0] ?? arr![1]/*]ac*/; Console.WriteLine(ac);
        var ad = /*[ad*/(arr, f1) is ({ Length: 3 }, 2)/*]ad*/; Console.WriteLine(ad);
        var ae = /*[ae*/new List<int> { 1, G(2) } is [1, 2]/*]ae*/; Console.WriteLine(ae);
        var af = /*[af*/arr.Length > 1 && arr is not null and { Length: > 2 or < 0 }/*]af*/; Console.WriteLine(af);
    }
    static void Main() { new C().M(); }
}
record Rc(int A, int B = /*[x*/2/*]x*/) { public int S => /*[y*/A + B/*]y*/; public Rc Dbl() => /*[z*/this with { A = A * 2 }/*]z*/; }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
