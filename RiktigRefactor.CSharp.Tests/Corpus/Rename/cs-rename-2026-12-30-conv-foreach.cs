// ATTACK a GetEnumerator
// ATTACK b GetEnumerator
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
class A : IEnumerable<int> { IEnumerator<int> IEnumerable<int>.GetEnumerator() { yield return 1; } System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null!; public List<int>.Enumerator /*@a*/G() => new List<int> { 5 }.GetEnumerator(); }
static class X { public static IEnumerator<int> /*@b*/Q(this B b) { yield return 3; } } class B { public IEnumerator<int> GetEnumerator(int i = 0) { yield return 1; } }
class P { static void Main() { foreach (var x in new A()) Console.WriteLine(x); foreach (var x in new B().GetEnumerator()) Console.WriteLine(x); } } static class Y { public static IEnumerator<int> GetEnumerator(this IEnumerator<int> e) => e; }
