// ATTACK set Fresh
// ATTACK key Fresh
// ATTACK tryget Fresh
using System;
using System.Collections.Generic;
using System.Linq;
class Bumping : IEqualityComparer<int[]>
{
    public bool Equals(int[]? a, int[]? b) => a!.SequenceEqual(b!);
    public int GetHashCode(int[] a) { var h = a[0]; a[0] += 10; return h; }
}
class Holder
{
    public HashSet<int[]> Set = new(new Bumping());
    public Dictionary<int[], string> Map = new(new Bumping());
}
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static void A(Holder h)
    {
        for (var i = 0; i < 2; i++) L(h.Set.Contains(/*[set*/new[] { 1, 2 }/*]set*/));
    }
    static void B(Holder h)
    {
        for (var i = 0; i < 2; i++) L(h.Map.ContainsKey(/*[key*/new[] { 1, 2 }/*]key*/));
    }
    static void C(Holder h)
    {
        for (var i = 0; i < 2; i++) L(h.Map.TryGetValue(/*[tryget*/new[] { 1, 2 }/*]tryget*/, out var v) + " " + v);
    }
    static void Main()
    {
        var h = new Holder();
        h.Set.Add(new[] { 1, 2 });
        h.Map.Add(new[] { 1, 2 }, "one-two");
        A(h); B(h); C(h);
    }
}
