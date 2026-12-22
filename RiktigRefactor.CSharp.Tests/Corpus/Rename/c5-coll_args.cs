// ATTACK a cap
// ATTACK b size
// ATTACK c Make
using System.Collections; using System.Collections.Generic; using System.Runtime.CompilerServices;
class L : IEnumerable<int> { public int Cap; List<int> l = new(); public L() { } public L(int /*@a*/capacity) { Cap = capacity; } public void Add(int x) => l.Add(x); public IEnumerator<int> GetEnumerator() => l.GetEnumerator(); IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
[CollectionBuilder(typeof(B), nameof(B.Create))] class M : IEnumerable<int> { public int N; public IEnumerator<int> GetEnumerator() { yield break; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
static class B { public static M /*@c*/Create(int /*@b*/extra, System.ReadOnlySpan<int> s) => new M { N = s.Length + extra }; public static M Create(System.ReadOnlySpan<int> s) => new M { N = s.Length }; }
class P { static void Main() { L l = [with(capacity: 10), 1, 2]; M m = [with(extra: 100), 1, 2, 3]; M m2 = [1]; System.Console.WriteLine(l.Cap + " " + m.N + " " + m2.N); } }
