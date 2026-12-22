// ATTACK a Select
// ATTACK b Where
// ATTACK c Pick
// ATTACK d Select
// ATTACK e Cast
// ATTACK f OrderBy
// ATTACK g SelectMany
// ATTACK h Select
using System;
using System.Collections.Generic;
using System.Linq;
class Src
{
    public IEnumerable<int> Items = new[] { 3, 1, 2 };
    public IEnumerable<string> /*@a*/Map(Func<int, int> f) => new[] { "custom select" };
    public Src /*@b*/Filter(Func<int, bool> f) { Console.WriteLine("custom where"); return this; }
    public IEnumerable<int> /*@c*/Select<T>(Func<int, T> f) => Items;
    public IEnumerable<int> /*@e*/Conv<T>() => new[] { 99 };
    public IEnumerable<int> /*@f*/Sort<K>(Func<int, K> f) => new[] { 77 };
}
class Src2 : IEnumerable<int>
{
    public IEnumerator<int> GetEnumerator() { yield return 1; yield return 2; }
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    public IEnumerable<int> /*@d*/Project(Func<int, int> f) => new[] { -5 };
    public IEnumerable<int> /*@g*/Flat(Func<int, IEnumerable<int>> f, Func<int, int, int> g) => new[] { -6 };
    public Func<Func<int, int>, IEnumerable<int>> /*@h*/Fld = f => new[] { -7 };
}
class P
{
    static void Main()
    {
        var s = new Src();
        foreach (var x in from i in s select i) Console.WriteLine(x);
        var s2 = new Src2();
        foreach (var x in from i in s2 where i > 0 select i + 1) Console.WriteLine(x);
        foreach (var x in from i in s2 from j in s2 select i * j) Console.WriteLine(x);
        foreach (var x in from i in s2 orderby i descending select i * 3) Console.WriteLine(x);
        foreach (var x in from int i in s2 select i + 5) Console.WriteLine(x);
    }
}
