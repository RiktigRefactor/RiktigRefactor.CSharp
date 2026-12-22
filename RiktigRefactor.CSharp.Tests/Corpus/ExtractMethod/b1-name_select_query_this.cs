// ATTACK sel Select
using System;
using System.Collections.Generic;
using System.Linq;
class C : IEnumerable<int> {
    public int[] data = { 1, 2, 3 };
    public IEnumerator<int> GetEnumerator() => ((IEnumerable<int>)data).GetEnumerator();
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => data.GetEnumerator();
    public IEnumerable<int> M() { Func<int, int> f = v => v + 1; var r = /*[sel*/data.Reverse().Select(f)/*]sel*/; return r.Concat(from q in this select q * 2); }
}
class P { static void Main() { Console.WriteLine(string.Join(",", new C().M())); } }
