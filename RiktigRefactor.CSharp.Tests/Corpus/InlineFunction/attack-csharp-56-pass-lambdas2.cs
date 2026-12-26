// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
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
    static void Main()
    {
        var data = new List<int> { 1, 5, 9 };
        var lazies = new List<IEnumerable<int>>();
        for (var i = 0; i < 3; i++)
        {
            var q = /*@a*/Above(i * 4, data);
            lazies.Add(q);
        }
        data.Add(20);
        foreach (var q in lazies) L(string.Join(",", q));
        var j = 0;
        while (j < 2)
        {
            var c = /*@b*/CountAbove(j, data);
            L(c);
            j++;
        }
        int low = 4;
        var e = /*@c*/Above(low, data);
        low = 100;
        L(string.Join(",", e));
        foreach (var m in new[] { 0, 6 })
            switch (m)
            {
                default:
                {
                    var s = /*@d*/Above(m, data);
                    lazies.Add(s);
                    break;
                }
            }
        foreach (var q in lazies) L(string.Join(",", q));
    }
}
