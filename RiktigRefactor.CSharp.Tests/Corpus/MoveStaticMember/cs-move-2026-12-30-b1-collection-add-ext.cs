// ATTACK a N.Q
// ATTACK b N.Q
using System;
using System.Collections;
using System.Collections.Generic;
using N;
class C : IEnumerable<int> { public string S = ""; public IEnumerator<int> GetEnumerator() => new List<int>().GetEnumerator(); IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
static class B { public static void /*@a*/Add(this C c, int i) => c.S += i;
  public static C /*@b*/Mk() => [1, 2]; }
class P
{
    static void Main() { var c = new C { 1, 2 }; Console.WriteLine(c.S); Console.WriteLine(B.Mk().S); }
}
namespace N { static class Q { } }
