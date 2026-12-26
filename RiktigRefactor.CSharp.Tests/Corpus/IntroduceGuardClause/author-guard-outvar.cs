// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        /*@a*/if (int.TryParse(a ? "1" : "z", out var k) && b)
        {
            L(k);
        }
        return int.TryParse("7", out var z) ? z : 0;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
