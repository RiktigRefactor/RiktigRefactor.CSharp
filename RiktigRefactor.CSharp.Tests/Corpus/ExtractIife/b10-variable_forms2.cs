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
// ATTACK p -
// ATTACK q -
// ATTACK r -
// ATTACK t -
// ATTACK u -
// ATTACK v -
// ATTACK w -
// ATTACK x -
// ATTACK y -
// ATTACK z -
// ATTACK aa -
// ATTACK ab -
// ATTACK ac -
// ATTACK ad -
using System.Runtime.InteropServices;
using System.Collections.Immutable;
struct S { public int x; public void Inc() => x++; public readonly int RO(Action b) { b(); return x; } }
delegate ref S RefFn();
static class X {
    extension(S[] a) { public ref S First => ref a[0]; public ref S FirstRef() => ref a[0]; }
    public static ref S OldFirst(this S[] a) => ref a[0];
    public static void RInc(this ref S s) => s.x++;
}
class C { public S[] arr = new S[1]; public ref S RP => ref arr[0]; public ref S this[int i] => ref arr[i]; public ref readonly S ROP => ref arr[0]; }
class P {
    static S[] arr = new S[2]; static S[,] arr2 = new S[1, 1];
    static int M(in S v, Action bump) { bump(); return v.x; }
    static void Main() {
        var s = new S(); var c = new C(); RefFn fn = () => ref arr[0]; var list = new List<S> { new S() };
        ref S Loc() => ref arr[0];
        /*[a*/s!/*]a*/.Inc(); Console.WriteLine(s.x);
        /*[b*/arr[0]!/*]b*/.Inc(); Console.WriteLine(arr[0].x);
        /*[c*/arr.First/*]c*/.Inc(); Console.WriteLine(arr[0].x);
        /*[d*/arr.FirstRef()/*]d*/.Inc(); Console.WriteLine(arr[0].x);
        /*[e*/arr.OldFirst()/*]e*/.Inc(); Console.WriteLine(arr[0].x);
        /*[f*/fn()/*]f*/.Inc(); Console.WriteLine(arr[0].x);
        /*[g*/Loc()/*]g*/.Inc(); Console.WriteLine(arr[0].x);
        /*[h*/arr[^1]/*]h*/.Inc(); Console.WriteLine(arr[1].x);
        /*[i*/arr2[0, 0]/*]i*/.Inc(); Console.WriteLine(arr2[0, 0].x);
        /*[j*/c.RP/*]j*/.Inc(); Console.WriteLine(c.arr[0].x);
        /*[k*/c[0]/*]k*/.Inc(); Console.WriteLine(c.arr[0].x);
        /*[l*/CollectionsMarshal.AsSpan(list)[0]/*]l*/.Inc(); Console.WriteLine(list[0].x);
        /*[m*/fn.Invoke()/*]m*/.Inc(); Console.WriteLine(arr[0].x);
        /*[n*/c!.arr![0]/*]n*/.Inc(); Console.WriteLine(c.arr[0].x);
        Console.WriteLine(M(/*[p*/c.ROP/*]p*/, () => c.arr[0].x += 100));
        Console.WriteLine(/*[q*/c.ROP/*]q*/.RO(() => c.arr[0].x += 100));
        Console.WriteLine(M(/*[r*/arr.First/*]r*/, () => arr[0].x += 100));
        Console.WriteLine(M(/*[t*/fn()/*]t*/, () => arr[0].x += 100));
        Console.WriteLine(M(/*[u*/arr[0]!/*]u*/, () => arr[0].x += 100));
        Console.WriteLine(/*[v*/arr[0]!/*]v*/.RO(() => arr[0].x += 100));
        /*[w*/arr.First/*]w*/ = new S { x = -1 }; Console.WriteLine(arr[0].x);
        /*[x*/arr.First/*]x*/.RInc(); Console.WriteLine(arr[0].x);
        /*[y*/arr.First.x/*]y*/++; Console.WriteLine(arr[0].x);
        var im = ImmutableArray.Create(new S());
        Console.WriteLine(M(/*[z*/im.ItemRef(0)/*]z*/, () => { }));
        /*[aa*/arr[0]!.x/*]aa*/ += 5; Console.WriteLine(arr[0].x);
        /*[ab*/this_()/*]ab*/.Inc();
        var t = (a: new S(), b: 1);
        /*[ac*/t!.a/*]ac*/.Inc(); Console.WriteLine(t.a.x);
        /*[ad*/t.a!/*]ad*/.Inc(); Console.WriteLine(t.a.x);
    }
    static S this_() => default;
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
