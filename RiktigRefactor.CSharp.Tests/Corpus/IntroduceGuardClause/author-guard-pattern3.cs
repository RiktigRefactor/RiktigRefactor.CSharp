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
        /*@a*/if (o is not int k)
        {
            return 3;
        }
        else
        {
            L(k);
        }
        return k;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
