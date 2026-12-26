// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    class R : IDisposable { string n; public R(string n) { this.n = n; L("open " + n); } public void Dispose() => L("close " + n); }
    static int F(bool c)
    {
        try
        {
            /*@a*/if (c)
            {
                return 1;
            }
            else
            {
                using var r = new R("a");
                L("work");
            }
        }
        finally { L("finally"); }
        return 2;
    }
    static int G(bool c)
    {
        for (int i = 0; i < 2; i++)
        {
            /*@b*/if (c)
            {
                using var r = new R("b" + i);
                L("work");
            }
            else
            {
                continue;
            }
        }
        return 2;
    }
    static int H(int k, bool c)
    {
        switch (k)
        {
            case 1:
                /*@c*/if (c)
                {
                    return 1;
                }
                else
                {
                    using var r = new R("c");
                    return 3;
                }
        }
        return 2;
    }
    static int I(bool c)
    {
        {
            /*@d*/if (c)
            {
                return 1;
            }
            else
            {
                top: using var r = new R("d");
                L("work");
            }
        }
        L("after");
        return 2;
    }
    static void Main() { L(F(true)); L(F(false)); L(G(true)); L(G(false)); L(H(1, true)); L(H(1, false)); L(I(true)); L(I(false)); }
}
