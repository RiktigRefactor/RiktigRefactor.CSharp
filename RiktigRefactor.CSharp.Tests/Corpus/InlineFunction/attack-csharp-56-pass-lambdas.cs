// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MyInt = System.Int32;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static List<Func<int>> fs = new();
    static IEnumerable<int> Above(int min, List<int> items)
    {
        var big = items.Where(x => x > min);
        return big;
    }
    static int CountAbove(int min, List<int> items)
    {
        var limit = min + 1;
        var n = items.Count(x => x >= limit);
        return n;
    }
    static int Keep(int v)
    {
        fs.Add(() => v);
        return v;
    }
    static void Main()
    {
        var items = new List<int> { 1, 5, 9 };
        var lazies = new List<IEnumerable<int>>();
        for (var i = 0; i < 3; i++)
        {
            var q = /*@a*/Above(i * 4, items);
            lazies.Add(q);
        }
        items.Add(20);
        foreach (var q in lazies) L(string.Join(",", q));
        var j = 0;
        while (j < 2)
        {
            var c = /*@b*/CountAbove(j, items);
            L(c);
            j++;
        }
        int min = 4;
        var e = /*@c*/Above(min, items);
        min = 100;
        L(string.Join(",", e));
        {
            int k = 0;
        again:
            var c2 = /*@d*/CountAbove(k, items);
            L(c2);
            k++;
            if (k < 2) goto again;
        }
        var kept = /*@e*/Keep(3);
        L(kept + fs.Count);
        switch (items.Count)
        {
            case 4:
            {
                var s = /*@f*/Above(6, items);
                L(s.Count());
                break;
            }
        }
    }
}
