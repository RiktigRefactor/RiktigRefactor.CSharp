// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int F(bool c)
    {
        int n = 0;
        top: /*@a*/if (c)
        {
            n++;
        }
        else
        {
            return n;
        }
        if (n < 3) goto top;
        return n + 10;
    }
    static int G(bool c)
    {
        int n = 0;
        /*@b*/if (c)
        {
            again:
            n++;
            if (n < 3) goto again;
        }
        else
        {
            return -1;
        }
        return n;
    }
    static int H(bool c)
    {
        int n = 0;
        {
            again:
            n++;
            if (n < 2) goto again;
        }
        /*@c*/if (c)
        {
            again:
            n++;
            if (n < 5) goto again;
        }
        return n;
    }
    static void Main() { L(F(true)); L(F(false)); L(G(true)); L(G(false)); L(H(true)); L(H(false)); }
}
