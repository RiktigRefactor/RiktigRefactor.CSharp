// ATTACK a Size
// ATTACK b Count
// ATTACK c Length
using System.Collections; using System.Collections.Generic;
class C : IEnumerable<int> { public int /*@a*/Count { get { System.Console.WriteLine("Count"); return 2; } } public IEnumerator<int> GetEnumerator() { yield return 1; yield return 2; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
class C2 : IEnumerable<int> { public int /*@b*/Size { get { System.Console.WriteLine("Size"); return 2; } } public int /*@c*/Len { get { System.Console.WriteLine("Len"); return 2; } } public IEnumerator<int> GetEnumerator() { yield return 1; yield return 2; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
class P { static void Main() { int[] a = [.. new C(), 5]; List<int> l = [.. new C2()]; int[] b = [.. new C2()]; System.Collections.Immutable.ImmutableArray<int> im = [.. new C()]; System.Console.WriteLine(a.Length + l.Count + b.Length + im.Length + new C2().Size + new C2().Len); } }
