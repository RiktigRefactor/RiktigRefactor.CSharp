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
// ATTACK q -
// ATTACK r -
// ATTACK s -
struct S : IComparable<S>, IEquatable<S> { public int x; public override string ToString() => "S" + (x++); public override int GetHashCode() => x++; public override bool Equals(object? o) { x++; return true; }
    public int CompareTo(S o) { x++; return 0; } public bool Equals(S o) { x++; return true; } }
class P {
    static void Main() {
        S? ns = new S(); var t = (new S(), 1); var kv = new KeyValuePair<S, int>(new S(), 1); var t1 = ValueTuple.Create(new S());
        var a = /*[a*/ns.ToString()/*]a*/; Console.WriteLine(ns.Value.x);
        var b = /*[b*/ns.GetHashCode()/*]b*/; Console.WriteLine(ns.Value.x);
        var c = /*[c*/ns.Equals(null)/*]c*/; Console.WriteLine(ns.Value.x);
        var d = /*[d*/t.ToString()/*]d*/; Console.WriteLine(t.Item1.x);
        var e = /*[e*/t.GetHashCode()/*]e*/; Console.WriteLine(t.Item1.x);
        var f = /*[f*/t.Equals(t)/*]f*/; Console.WriteLine(t.Item1.x);
        var g = /*[g*/t.CompareTo(t)/*]g*/; Console.WriteLine(t.Item1.x);
        var h = /*[h*/kv.ToString()/*]h*/; Console.WriteLine(kv.Key.x);
        var i = /*[i*/t1.ToString() + t1.GetHashCode()/*]i*/; Console.WriteLine(t1.Item1.x);
        /*[j*/Console.WriteLine(ns.ToString());/*]j*/ Console.WriteLine(ns.Value.x);
        /*[k*/Console.WriteLine(t.ToString());/*]k*/ Console.WriteLine(t.Item1.x);
        var l = /*[l*/ns.HasValue && ns.Value.x > -1 && ns.GetValueOrDefault().x > -1/*]l*/; Console.WriteLine(ns.Value.x);
        var m = /*[m*/ns?.ToString()/*]m*/; Console.WriteLine(ns.Value.x);
        var n = /*[n*/"" + ns + t/*]n*/; Console.WriteLine(ns.Value.x + " " + t.Item1.x);
        var q = /*[q*/EqualityComparer<S?>.Default.Equals(ns, ns)/*]q*/; Console.WriteLine(ns.Value.x);
        int? ni = 5; var r = /*[r*/ni.ToString() + ni.GetHashCode() + ni.Equals(5)/*]r*/; Console.WriteLine(r);
        var u = (1, "a"); var s = /*[s*/u.ToString() + u.GetHashCode() + u.Equals(u) + u.CompareTo(u)/*]s*/; Console.WriteLine(s.Length > 0);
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
