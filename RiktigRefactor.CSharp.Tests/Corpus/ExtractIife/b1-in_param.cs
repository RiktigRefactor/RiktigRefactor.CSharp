// ATTACK r -
// ATTACK sel -
// ATTACK a -
// ATTACK b -
// ATTACK o -
struct S { public int x; public void Inc() => x++; public readonly void Show() { /*[r*/Inc(); Console.WriteLine(x);/*]r*/ } }
class P {
    static int sf = 1;
    static void M(in S s) { /*[sel*/s.Inc(); Console.WriteLine(s.x);/*]sel*/ }
    static int A(in int v, Action bump) { return /*[a*/Call(bump) + v/*]a*/; }
    static int R(ref int v, Action bump) { return /*[b*/Call(bump) + v/*]b*/; }
    static int Call(Action a) { a(); return 0; }
    static void O(out int v) { v = 1; /*[o*/v = 2; Console.WriteLine(sf);/*]o*/ }
    static void Main() {
        var s = new S(); M(s); s.Show(); Console.WriteLine(s.x);
        Console.WriteLine(A(in sf, () => sf += 10));
        Console.WriteLine(R(ref sf, () => sf += 10));
        O(out sf); Console.WriteLine(sf);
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
