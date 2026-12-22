// ATTACK a Join
// ATTACK b GroupJoin
// ATTACK c GroupBy
// ATTACK d ThenBy
// ATTACK e OrderByDescending
// ATTACK f ThenByDescending
// ATTACK g GroupBy
// ATTACK h AddRange
// ATTACK i Cast
using System;
using System.Collections.Generic;
using System.Linq;
class Src : IEnumerable<int>
{
    public IEnumerator<int> GetEnumerator() { yield return 1; yield return 2; }
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    public IEnumerable<int> /*@a*/J1(IEnumerable<int> inner, Func<int, int> ok, Func<int, int> ik, Func<int, int, int> r) => new[] { -1 };
    public IEnumerable<int> /*@b*/J2(IEnumerable<int> inner, Func<int, int> ok, Func<int, int> ik, Func<int, IEnumerable<int>, int> r) => new[] { -2 };
    public IEnumerable<IGrouping<int, int>> /*@c*/G1(Func<int, int> k) => Enumerable.Empty<IGrouping<int, int>>();
    public IEnumerable<int> /*@g*/G2(Func<int, int> k, Func<int, int> e) => new[] { -3 };
    public IOrderedEnumerable<int> /*@e*/O1(Func<int, int> k) => new[] { -4 }.OrderBy(x => x);
    public IEnumerable<int> /*@i*/C1<T>() => new[] { -9 };
}
class Ord : IOrderedEnumerable<int>
{
    public IOrderedEnumerable<int> CreateOrderedEnumerable<K>(Func<int, K> k, IComparer<K>? c, bool d) => this;
    public IEnumerator<int> GetEnumerator() { yield return 7; }
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    public IEnumerable<int> /*@d*/T1(Func<int, int> k) => new[] { -5 };
    public IEnumerable<int> /*@f*/T2(Func<int, int> k) => new[] { -6 };
}
class Src2 { public Ord OrderBy(Func<int, int> k) => new Ord(); public Ord OrderByDescending(Func<int, int> k) => new Ord(); }
class Coll : IEnumerable<int>
{
    public List<int> L = new();
    public void Add(int x) => L.Add(x);
    public void /*@h*/AddMany(IEnumerable<int> xs) => L.Add(-100);
    public IEnumerator<int> GetEnumerator() => L.GetEnumerator();
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}
class P
{
    static void Main()
    {
        var s = new Src();
        Console.WriteLine(string.Join(",", from a in s join b in s on a equals b select a + b));
        Console.WriteLine(string.Join(",", from a in s join b in s on a equals b into g select a + g.Count()));
        Console.WriteLine(string.Join(",", from a in s group a by a % 2 into g select g.Key));
        Console.WriteLine(string.Join(",", from a in s group a * 2 by a));
        Console.WriteLine(string.Join(",", from a in s orderby a descending select a));
        Console.WriteLine(string.Join(",", from a in new Src2() orderby a, a + 1 select a));
        Console.WriteLine(string.Join(",", from a in new Src2() orderby a descending, a + 1 descending select a));
        int[] xs = { 1, 2 };
        Coll c = [.. xs, 3];
        Console.WriteLine(string.Join(",", c));
        Console.WriteLine(string.Join(",", from int a in s select a));
    }
}
