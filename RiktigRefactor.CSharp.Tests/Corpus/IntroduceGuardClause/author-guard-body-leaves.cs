// ATTACK a -
// ATTACK b -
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
        else if (b)
        {
            n = 2;
        }
        else
        {
            n = 3;
        }
        /*@b*/if (n == 2)
            return 7;
        else
            n = 8;
        return n;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
