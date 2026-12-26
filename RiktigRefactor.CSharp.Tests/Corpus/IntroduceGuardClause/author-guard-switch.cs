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
        int n = a ? 1 : 2;
        switch (n)
        {
            case 1:
                /*@a*/if (b)
                {
                    n = 5;
                }
                break;
            case 2:
                /*@b*/if (b)
                {
                    n = 6;
                }
                else
                {
                    goto case 1;
                }
                n++;
                break;
        }
        /*@c*/if (n == 5) return 1;
        else { int q = 3; n += q; }
        return n;
    }
    static void Main() { foreach (var a in new[] { true, false }) foreach (var b in new[] { true, false }) L(F(a, b)); }
}
