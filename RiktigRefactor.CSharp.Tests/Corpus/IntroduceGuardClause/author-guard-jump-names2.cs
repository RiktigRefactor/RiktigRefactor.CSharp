// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        int n = 4;
        /*@a*/if (a)
        {
            n = 3;
        }
        return Id(n) + Id<int>(n) + new List<int> { n }.Count + (n is > 2 and < 9 ? 1 : 0);
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
    static T Id<T>(T t) => t;
}
