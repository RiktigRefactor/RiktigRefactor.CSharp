// ATTACK a Q
using System;
using System.Linq;
using System.Collections.Generic;
class P
{
    public static List<Func<int,int>> Seen = new();
    public static IEnumerable<int> /*@a*/F(S s) => from x in s select x + 1;
    public static IEnumerable<int> G(S s) => from x in s select x + 1;
    static void Main() { F(new S()); F(new S()); G(new S());
      Console.WriteLine(ReferenceEquals(Seen[0], Seen[1]) + " " + ReferenceEquals(Seen[0].Target, Seen[2].Target)); }
}
class S { public IEnumerable<int> Select(Func<int,int> f) { P.Seen.Add(f); return new[] { f(1) }; } }
class Q { }
