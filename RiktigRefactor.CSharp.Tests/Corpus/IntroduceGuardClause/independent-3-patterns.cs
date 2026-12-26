// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int F(object o)
    {
        /*@a*/if (o is not string s)
        {
            L("not string");
        }
        else
        {
            return s.Length;
        }
        return -1;
    }
    static int G(object o)
    {
        /*@b*/if (!(o is string s))
        {
            L("not string");
        }
        else
        {
            return s.Length;
        }
        return -1;
    }
    static int H(object o, bool flag)
    {
        /*@c*/if (o is int n && n > 2 || flag)
        {
            L("yes");
        }
        return 7;
    }
    static int I(double x, double y)
    {
        /*@d*/if (!(x < y))
        {
            L("ge-or-nan");
        }
        else
        {
            return 1;
        }
        return 0;
    }
    static int J(int? x)
    {
        /*@e*/if (x > 3)
        {
            L("big");
        }
        else
        {
            return 1;
        }
        return 0;
    }
    static int K(string? s)
    {
        /*@f*/if (s is { Length: > 2 } t)
        {
            L(t);
        }
        return s?.Length ?? -1;
    }
    static void Main() { L(F("ab")); L(F(1)); L(G("ab")); L(G(1)); L(H(3, false)); L(H(1, false)); L(H("x", true)); L(I(1, 2)); L(I(double.NaN, 2)); L(I(3, 2)); L(J(null)); L(J(5)); L(J(1)); L(K(null)); L(K("abcd")); L(K("a")); }
}
