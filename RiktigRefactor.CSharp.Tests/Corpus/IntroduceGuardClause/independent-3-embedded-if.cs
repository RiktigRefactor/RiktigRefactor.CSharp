// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int F(bool c, bool d)
    {
        while (c)
            /*@a*/if (d) return 1; else c = false;
        return 0;
    }
    static int G(bool c, bool d)
    {
        if (c)
            /*@b*/if (d)
                L("d");
            else
                return 5;
        return 0;
    }
    static int H(bool c, bool d)
    {
        /*@c*/if (c)
            if (d)
                L("d");
            else
                L("not d");
        return 0;
    }
    static int I(bool c, bool d)
    {
        /*@d*/if (c)
            return 1;
        else if (d)
            L("d");
        else
            L("neither");
        return 0;
    }
    static int J(bool c, bool d)
    {
        /*@e*/if (c)
            foreach (var x in new[] { 1, 2 })
                if (d) L(x);
        return 0;
    }
    static void Main() { foreach (var c in new[] { true, false }) foreach (var d in new[] { true, false }) { L(F(c, d)); L(G(c, d)); L(H(c, d)); L(I(c, d)); L(J(c, d)); } }
}
