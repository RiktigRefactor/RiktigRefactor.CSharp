// ATTACK a Q
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
[CollectionBuilder(typeof(B), "Create")]
class C : IEnumerable<int> { public string S = ""; public IEnumerator<int> GetEnumerator() => new List<int>().GetEnumerator(); IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
static class B { public static C /*@a*/Create(ReadOnlySpan<int> s) => new C { S = "n" + s.Length }; }
class P
{
    static void Main() { C c = [1, 2]; Console.WriteLine(c.S); Console.WriteLine(B.Create([1]).S); }
}
class Q { }
