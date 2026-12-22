// ATTACK 1 B.T
// ATTACK 2 B.T
// ATTACK 3 B.T
// ATTACK 4 B.T
// ATTACK 5 B.T
// ATTACK 6 B.T
// ATTACK 7 B.T
// ATTACK 8 B.T
// ATTACK 9 B.T
// ATTACK 10 A.T2
// ATTACK 11 A.T2
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
public class Coll { public string Tag = "c"; }
public class AE : IAsyncEnumerator<int> { public int V; bool done; public int Current => V; public ValueTask<bool> MoveNextAsync() { var r = !done; done = true; return new(r); } public ValueTask DisposeAsync() => default; }
static class Fallback {
    public static Coll SelectMany(this object o, Func<int, Coll> f, Func<int, int, int> g) => new Coll { Tag = "Fallback.SelectMany" };
    public static Coll OrderBy(this object o, Func<int, int> f) => new Coll { Tag = "Fallback.OrderBy" };
    public static Coll ThenBy(this object o, Func<int, int> f) => new Coll { Tag = "Fallback.ThenBy" };
    public static Coll GroupBy(this object o, Func<int, int> f) => new Coll { Tag = "Fallback.GroupBy" };
    public static Coll Join(this object o, Coll i, Func<int, int> a, Func<int, int> b, Func<int, int, int> r) => new Coll { Tag = "Fallback.Join" };
    public static Coll Cast<X>(this object o) => new Coll { Tag = "Fallback.Cast" };
    public static Coll Select(this object o, Func<int, int> f) => (Coll)o;
    public static AE GetAsyncEnumerator(this object o, CancellationToken ct = default) => new AE { V = 9 };
    public static Coll OrderByDescending(this object o, Func<int, int> f) => new Coll { Tag = "Fallback.OrderByDescending" };
    public static Coll GroupJoin(this object o, Coll i, Func<int, int> a, Func<int, int> b, Func<int, Coll, int> r) => new Coll { Tag = "Fallback.GroupJoin" };
    public static string ViaStatic(this object o) => "Fallback.ViaStatic";
    public static IEnumerator<int> GetEnumerator(this object o) { yield return 9; }
}
namespace A {
    public static class S {
        public static Coll /*@1*/SelectMany(this Coll o, Func<int, Coll> f, Func<int, int, int> g) => new Coll { Tag = "A.SelectMany" };
        public static Coll /*@2*/OrderBy(this Coll o, Func<int, int> f) => new Coll { Tag = "A.OrderBy" };
        public static Coll /*@3*/ThenBy(this Coll o, Func<int, int> f) => new Coll { Tag = "A.ThenBy" };
        public static Coll /*@4*/GroupBy(this Coll o, Func<int, int> f) => new Coll { Tag = "A.GroupBy" };
        public static Coll /*@5*/Join(this Coll o, Coll i, Func<int, int> a, Func<int, int> b, Func<int, int, int> r) => new Coll { Tag = "A.Join" };
        public static Coll /*@6*/Cast<X>(this Coll o) => new Coll { Tag = "A.Cast" };
        public static AE /*@7*/GetAsyncEnumerator(this Coll o, CancellationToken ct = default) => new AE { V = 1 };
        public static Coll /*@8*/OrderByDescending(this Coll o, Func<int, int> f) => new Coll { Tag = "A.OrderByDescending" };
        public static Coll /*@9*/GroupJoin(this Coll o, Coll i, Func<int, int> a, Func<int, int> b, Func<int, Coll, int> r) => new Coll { Tag = "A.GroupJoin" };
    }
    public static class S1 {
        public static string /*@10*/ViaStatic(this Coll o) => "A.ViaStatic";
        public static IEnumerator<int> /*@11*/GetEnumerator(this Coll o) { yield return 1; }
    }
    public static class T2 { }
}
namespace B { public static class T { } }
namespace C {
    using A;
    static class Use {
        public static async Task Run(Coll o) {
            Console.WriteLine((from x in o from y in o select x).Tag);
            Console.WriteLine((from x in o orderby x select x).Tag);
            Console.WriteLine((from x in o orderby x, x select x).Tag);
            Console.WriteLine((from x in o group x by x).Tag);
            Console.WriteLine((from x in o join y in o on x equals y select x).Tag);
            Console.WriteLine((from int x in o select x).Tag);
            await foreach (var v in o) Console.WriteLine(v);
            Console.WriteLine((from x in o orderby x descending select x).Tag);
            Console.WriteLine((from x in o join y in o on x equals y into g select x).Tag);
        }
    }
}
namespace D {
    using static A.S1;
    static class Use2 { public static void Run(Coll o) { Console.WriteLine(o.ViaStatic()); foreach (var x in o) Console.WriteLine(x); } }
}
static class Program { static void Main() { C.Use.Run(new Coll()).Wait(); D.Use2.Run(new Coll()); } }
