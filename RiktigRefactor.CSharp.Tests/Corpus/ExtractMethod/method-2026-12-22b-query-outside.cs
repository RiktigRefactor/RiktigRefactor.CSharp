// ATTACK a Extracted
// ATTACK b Extracted
using System;
class My { public Delegate? Last; public My Select(Func<int, int> f) { Last = f; return this; } }
class P
{
    static bool Lambda<T>(My m)
    {
        var r = from x in m select x + 1;
        var first = m.Last!;
        Func<int> f;
        /*[a*/f = () => 1;/*]a*/
        return ReferenceEquals(f.Target, first.Target);
    }
    static bool Query<T>(My m)
    {
        Func<int> f = () => 1;
        /*[b*/var r = from x in m select x + 1;/*]b*/
        return ReferenceEquals(f.Target, m.Last!.Target);
    }
    static void Main() { Console.WriteLine(Lambda<int>(new My())); Console.WriteLine(Query<int>(new My())); }
}
