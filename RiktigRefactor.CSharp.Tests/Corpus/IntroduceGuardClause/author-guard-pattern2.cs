// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        object o = a ? 5 : "s";
        /*@a*/if (o is int k)
        {
            L(k);
        }
        else
        {
            return 4;
        }
        L(k);
        return 2;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
