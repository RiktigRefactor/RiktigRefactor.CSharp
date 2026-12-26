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
        return new { n, z = nameof(n) }.n + (n, 2).n;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
