// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        /*@a*/if (a)
        {
            return H();
        }
        else
        {
            int H() => 5;
            L(H());
        }
        return H();
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
    static int H() => 100;
}
