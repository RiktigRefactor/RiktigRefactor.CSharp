// ATTACK a -
// ATTACK b -
// ATTACK c -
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
class T { public void V() => Console.WriteLine("V"); public int I(byte b) { Console.WriteLine("byte"); return 1; } public int I(long b) { Console.WriteLine("long"); return 2; }
  public void O(object o) => Console.WriteLine("obj"); public void O(string s) => Console.WriteLine("str"); }
struct MS { public int x; public void Inc(int k) => x += k; }
static class X { public static string Kind(this int i) => "int"; public static string Kind(this object i) => "obj"; }
class P {
    static string Ov(int i) => "int"; static string Ov(object o) => "object";
    static void Main() {
        dynamic d = new T(); object o = "s"; string str = "q";
        /*[a*/d.V()/*]a*/;
        d.I(/*[b*/1/*]b*/);
        /*[c*/d.V();/*]c*/
        var n = /*[e*/(int)d.I(5L)/*]e*/; Console.WriteLine(Ov(n)); Console.WriteLine(n.Kind());
        /*[f*/d.O(o);/*]f*/
        /*[g*/d.O(str);/*]g*/
        d.O(/*[h*/str + "x"/*]h*/);
        d.O(/*[i*/(object)str/*]i*/);
        var ms = new MS(); dynamic one = 1;
        /*[j*/ms.Inc(one);/*]j*/ Console.WriteLine(ms.x);
        var q = /*[k*/Ov(d)/*]k*/; Console.WriteLine(q);
        int five = 5;
        var z = /*[l*/five + 1/*]l*/; Console.WriteLine(Ov(z));
        dynamic dd = 5;
        var z2 = /*[m*/five + (int)dd/*]m*/; Console.WriteLine(z2.Kind());
        var z3 = /*[n*/dd + 1/*]n*/; Console.WriteLine(z3.GetType());
        /*[o*/Console.WriteLine(dd);/*]o*/
        var z4 = /*[p*/new List<dynamic> { dd }/*]p*/; Console.WriteLine(z4.GetType());
        try { /*[r*/d.Nope/*]r*/ = 3; } catch (Exception ex) { Console.WriteLine(ex.GetType().Name); }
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
