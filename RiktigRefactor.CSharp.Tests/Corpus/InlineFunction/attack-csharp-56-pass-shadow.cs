// ATTACK a x=min
// ATTACK b t=limit
// ATTACK c x=data
// ATTACK d min=x
// ATTACK e limit=t
// ATTACK f i=j,j=i
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int Above(int min, List<int> items)
    {
        var n = items.Count(x => x > min);
        return n;
    }
    static int AtLeast(int min, List<int> items)
    {
        var limit = min + 1;
        var n = items.Count(x => { var t = x; return t >= limit; });
        return n;
    }
    static int Grid(int size)
    {
        var s = 0;
        for (var i = 0; i < size; i++)
            for (var j = 0; j < i; j++)
                s += i * 10 + j;
        return s;
    }
    static void Main()
    {
        var data = new List<int> { 1, 5, 9 };
        {
            var r = /*@a*/Above(4, data);
            L(r);
        }
        {
            var r = /*@b*/AtLeast(4, data);
            L(r);
        }
        {
            var r = /*@c*/Above(0, data);
            L(r);
        }
        {
            var r = /*@d*/Above(6, data);
            L(r);
        }
        {
            var r = /*@e*/AtLeast(0, data);
            L(r);
        }
        {
            var r = /*@f*/Grid(4);
            L(r);
        }
    }
}
