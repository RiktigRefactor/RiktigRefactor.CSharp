// ATTACK a Reset
// ATTACK b Count
// ATTACK c TryFormat
// ATTACK d IsInfinity
using System;
using System.Collections.Generic;
class A : IReadOnlyCollection<int>, IUtf8SpanFormattable { int IReadOnlyCollection<int>.Count => 3; public int /*@b*/N => 4; public IEnumerator<int> GetEnumerator() { yield return 1; } System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator(); public void /*@a*/Q() { } public bool /*@c*/TF(Span<byte> d, out int w, ReadOnlySpan<char> f, IFormatProvider? p) { w = 0; return true; } bool IUtf8SpanFormattable.TryFormat(Span<byte> d, out int w, ReadOnlySpan<char> f, IFormatProvider? p) { w = 5; return true; } public static bool /*@d*/II(A a) => true; }
class P { static void Main() { IReadOnlyCollection<int> a = new A(); Console.WriteLine(a.Count); ((IUtf8SpanFormattable)a).TryFormat(default, out var w, default, null); Console.WriteLine(w); } }
