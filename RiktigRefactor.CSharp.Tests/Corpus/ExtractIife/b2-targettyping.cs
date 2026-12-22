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
// ATTACK ab -
// ATTACK ac -
// ATTACK ad -
// ATTACK ae -
// ATTACK af -
class A { public static implicit operator A(int i) { Console.WriteLine("convA"); return new A(); } }
class B { public static implicit operator B(int i) { Console.WriteLine("convB"); return new B(); } }
class P {
    static int F() { Console.WriteLine("F"); return 1; } static int G() { Console.WriteLine("G"); return 2; }
    static void L(FormattableString f) => Console.WriteLine("FS " + f.ArgumentCount);
    static void L(string s) => Console.WriteLine("str");
    static void L2(IFormattable f) => Console.WriteLine(f.GetType().Name.StartsWith("Concrete"));
    static void Main() {
        bool c = true; int x = 2; string? ns = null;
        (A, B) t = /*[a*/(F(), G())/*]a*/;
        int? n1 = /*[b*/c ? 1 : null/*]b*/;
        object o1 = /*[c*/c ? 1 : "s"/*]c*/;
        long l1 = /*[d*/x switch { 1 => 1, _ => 2 }/*]d*/; 
        object o2 = /*[e*/x switch { 1 => 1, _ => 2L }/*]e*/; Console.WriteLine(o2.GetType());
        int? n2 = /*[f*/x switch { 1 => 1, _ => null }/*]f*/;
        L(/*[g*/$"{x}"/*]g*/);
        L2(/*[h*/$"{x}"/*]h*/);
        FormattableString fs = /*[i*/$"{x}"/*]i*/;
        A a2 = /*[j*/F()/*]j*/;
        (long, object) t2 = /*[k*/(x, "s")/*]k*/; Console.WriteLine(t2);
        List<int> li = /*[l*/new()/*]l*/;
        int[] ar = /*[m*/[1, 2]/*]m*/;
        Func<int, int> fn = /*[n*/v => v + 1/*]n*/;
        Func<int> fn2 = /*[o*/F/*]o*/;
        var fn3 = /*[p*/F/*]p*/;
        var fn4 = /*[q*/() => 1/*]q*/;
        object o3 = /*[r*/() => 1/*]r*/; Console.WriteLine(o3.GetType());
        Delegate dl = /*[s*/(int v) => v/*]s*/; Console.WriteLine(dl.GetType());
        int dz = /*[t*/default/*]t*/;
        string s2 = ns ?? /*[u*/throw new Exception("u")/*]u*/;
        Span<int> sp = /*[v*/stackalloc int[2]/*]v*/;
        var t3 = /*[w*/(1, null as string)/*]w*/;
        (int a, int b) t4 = /*[x*/(a: 1, b: 2)/*]x*/;
        var t5 = /*[y*/(q: x, r: x)/*]y*/; Console.WriteLine(t5.q);
        A a3 = /*[z*/c ? F() : G()/*]z*/;
        object o4 = /*[aa*/x switch { 1 => F(), _ => "s" }/*]aa*/; Console.WriteLine(o4);
        double dd = /*[ab*/c ? 1 : 2.5/*]ab*/; Console.WriteLine(dd);
        var t6 = (/*[ac*/ns?.Length/*]ac*/, 2); Console.WriteLine(t6);
        IEnumerable<int> ie = /*[ad*/new[] { 1 }/*]ad*/; Console.WriteLine(ie.GetType());
        ReadOnlySpan<char> ros = /*[ae*/"abc"/*]ae*/; Console.WriteLine(ros.Length);
        ReadOnlySpan<int> ros2 = /*[af*/new[] { 1, 2 }/*]af*/; Console.WriteLine(ros2.Length);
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
