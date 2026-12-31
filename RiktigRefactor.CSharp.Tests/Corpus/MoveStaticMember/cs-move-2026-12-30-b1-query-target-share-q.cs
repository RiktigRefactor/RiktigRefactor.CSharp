// ATTACK a Q
using System;
using System.Collections.Generic;
class P
{
    public static List<Delegate> Seen = new();
    public static object /*@a*/F(S s) => from x in s where x > 1 select x + 1;
    static void Main() { F(new S()); Q.G();
      Console.WriteLine(ReferenceEquals(Seen[0].Target, Seen[2].Target)); }
}
class S { public S Select(Func<int,int> f) { P.Seen.Add(f); return this; } public S Where(Func<int,bool> f) { P.Seen.Add(f); return this; } }
class Q { public static void G() { Func<int> f = () => 1; P.Seen.Add(f); } }
