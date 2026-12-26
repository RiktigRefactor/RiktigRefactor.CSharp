// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static int F(bool a, bool b)
    {
        int n = 0;
        if (a)
            /*@a*/if (b) return 1;
            else n = 2;
        if (a) n++;
        else /*@b*/if (b) return 4;
        else n = 5;
        lab: /*@c*/if (b) return 6;
        else n++;
        if (n > 5) goto lab;
        return n;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
