// ATTACK sel Select
using System;
using System.Collections.Generic;
using System.Linq;
class C {
    public int[] data = { 1, 2, 3 };
    public IEnumerable<int> M() { Func<int, int> f = v => v + 1; var r = /*[sel*/data.Select(f)/*]sel*/; return r.Concat(from q in new W() select q * 2); }
    class W { }
}
static class WExt { public static IEnumerable<int> Select(this object w, Func<int, int> f) { yield return f(100); } }
class P { static void Main() { Console.WriteLine(string.Join(",", new C().M())); } }
