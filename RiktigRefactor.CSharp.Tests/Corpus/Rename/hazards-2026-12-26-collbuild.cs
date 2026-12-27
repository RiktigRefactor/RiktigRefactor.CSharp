// ATTACK a Create2
// ATTACK b Create
using System; using System.Collections; using System.Collections.Generic; using System.Runtime.CompilerServices;
[CollectionBuilder(typeof(Bld), "Create")] class L : IEnumerable<int> { public string W; public IEnumerator<int> GetEnumerator() => null; IEnumerator IEnumerable.GetEnumerator() => null; }
static class Bld { public static L /*@a*/Create(ReadOnlySpan<int> x) => new L { W = "span" + x.Length }; public static L /*@b*/Other(int x) => new L { W = "int" }; }
class P { static void Main() { L l = [1, 2]; Console.WriteLine(l.W); Console.WriteLine(Bld.Other(1).W); } }
