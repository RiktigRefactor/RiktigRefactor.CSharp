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
        /*@a*/if (a || b) n = 5; else return 9;
        /*@b*/if (n > 3) {
            n++;
        } else {
            return 8;
        }
        return n;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
