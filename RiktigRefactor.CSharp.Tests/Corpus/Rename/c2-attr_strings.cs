// ATTACK a Bar
// ATTACK b Make
// ATTACK c Disp
using System.Diagnostics; using System.Runtime.CompilerServices; using System.Collections; using System.Collections.Generic;
[DebuggerDisplay("{Foo}")] class C { public int /*@a*/Foo = 1; public string /*@c*/Show() => "s"; }
[CollectionBuilder(typeof(B), "Create")] class L : IEnumerable<int> { public int N; public IEnumerator<int> GetEnumerator() { yield break; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
static class B { public static L /*@b*/Create(System.ReadOnlySpan<int> s) => new L { N = s.Length }; }
class P { static void Main() { L l = [1, 2, 3]; System.Console.WriteLine(l.N + new C().Foo + new C().Show()); } }
