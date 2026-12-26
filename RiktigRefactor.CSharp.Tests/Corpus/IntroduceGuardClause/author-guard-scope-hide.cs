// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        int n = 0;
        /*@a*/if (a)
        {
            return 1;
        }
        else
        {
            int w = 3;
            n = w;
        }
        n += w;
        return n;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
    static int w = 100;
}
