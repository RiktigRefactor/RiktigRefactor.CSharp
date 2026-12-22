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
// ATTACK u -
// ATTACK v -
// ATTACK w -
// ATTACK x -
// ATTACK y -
struct S { public int x; public void Inc() => x++; public In inner; public readonly int RO(Action b) { b(); return x; } }
struct In { public int x; public void Inc() => x++; }
class C { public S s; public static S ss; public S SP { get; set; } }
class P {
    static S[] arr = new S[1];
    static S st;
    static ref S GetRef() => ref arr[0];
    static ref S RefProp => ref arr[0];
    static int M(in S v, Action bump) { bump(); return v.x; }
    static void Main() {
        var c = new C(); var s = new S(); var t = (new S(), 1); Span<S> sp = arr;
        /*[a*/arr[0]/*]a*/.Inc(); Console.WriteLine(arr[0].x);
        /*[b*/c.s/*]b*/.Inc(); Console.WriteLine(c.s.x);
        /*[c*/C.ss/*]c*/.Inc(); Console.WriteLine(C.ss.x);
        /*[d*/(s)/*]d*/.Inc(); Console.WriteLine(s.x);
        /*[e*/t.Item1/*]e*/.Inc(); Console.WriteLine(t.Item1.x);
        /*[f*/GetRef()/*]f*/.Inc(); Console.WriteLine(arr[0].x);
        /*[g*/RefProp/*]g*/.Inc(); Console.WriteLine(arr[0].x);
        /*[h*/sp[0]/*]h*/.Inc(); Console.WriteLine(arr[0].x);
        /*[i*/arr[0].inner/*]i*/.Inc(); Console.WriteLine(arr[0].inner.x);
        /*[j*/st/*]j*/.Inc(); Console.WriteLine(st.x);
        Console.WriteLine(M(/*[k*/arr[0]/*]k*/, () => arr[0].x += 100));
        Console.WriteLine(M(/*[l*/c.s/*]l*/, () => c.s.x += 100));
        Console.WriteLine(M(/*[m*/st/*]m*/, () => st.x += 100));
        Console.WriteLine(/*[n*/st/*]n*/.RO(() => st.x += 100));
        Console.WriteLine(/*[o*/c.s/*]o*/.RO(() => c.s.x += 100));
        Console.WriteLine(M(/*[p*/GetRef()/*]p*/, () => arr[0].x += 100));
        /*[q*/c.SP/*]q*/.ToString();
        /*[r*/(a: s, b: 1).a/*]r*/.Inc();
        /*[u*/arr[0]/*]u*/ = new S { x = 1000 }; Console.WriteLine(arr[0].x);
        /*[v*/arr[0].x/*]v*/++; Console.WriteLine(arr[0].x);
        /*[w*/c.SP/*]w*/ = new S(); 
        (/*[x*/s.x/*]x*/, _) = (5, 6); Console.WriteLine(s.x);
        /*[y*/(s.x, t.Item2)/*]y*/ = (8, 9); Console.WriteLine(s.x);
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
