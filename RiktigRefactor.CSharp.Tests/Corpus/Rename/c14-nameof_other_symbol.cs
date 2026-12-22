// ATTACK a Make
// ATTACK b y
using System.Collections; using System.Collections.Generic; using System.Runtime.CompilerServices;
class Unrelated { public static void /*@a*/Create() { } public int /*@b*/x; }
[CollectionBuilder(typeof(B), nameof(Unrelated.Create))] class L : IEnumerable<int> { public string N = ""; public IEnumerator<int> GetEnumerator() { yield break; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
static class B { public static L Create(System.ReadOnlySpan<int> s) => new L { N = "Create" }; public static L Make(System.ReadOnlySpan<int> s) => new L { N = "Make" }; }
class P { static void Chk(bool x, bool y, [CallerArgumentExpression(nameof(Unrelated.x))] string? e = null) => System.Console.WriteLine(e); static void Main() { L l = [1, 2, 3]; System.Console.WriteLine(l.N); Chk(1 == 1, 2 == 2); } }
