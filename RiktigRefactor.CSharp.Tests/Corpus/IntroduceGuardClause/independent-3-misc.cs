// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    struct B3 { public bool v; public static bool operator !(B3 b) => true; public static implicit operator bool(B3 b) => b.v; }
    static int F(B3 b)
    {
        /*@a*/if (!b)
        {
            L("not");
        }
        else
        {
            return 0;
        }
        return 1;
    }
    static int G(dynamic d)
    {
        /*@b*/if (d)
        {
            L("dyn");
        }
        return 1;
    }
    static int H(bool? b)
    {
        /*@c*/if (b == true)
        {
            L("true");
        }
        else
        {
            return 0;
        }
        return 1;
    }
    static int I(bool a, bool b)
    {
        /*@d*/if (a ? b : !b)
        {
            L("t");
        }
        return 1;
    }
    static int J(bool a, bool b)
    {
        bool r;
        /*@e*/if (r = a | b)
        {
            L("t");
        }
        else
        {
            return r ? 5 : 0;
        }
        return 1;
    }
    static unsafe int K(int[] xs, bool c)
    {
        fixed (int* p = xs)
        {
            /*@f*/if (c)
            {
                int* q = p + 1;
                L(*q);
            }
            else
            {
                return *p;
            }
            return p[2];
        }
    }
    static int M(bool c)
    {
        int n = 0;
        do
        {
            n++;
            /*@g*/if (n < 3)
            {
                continue;
            }
            else
            {
                int z = n * 2;
                Func<int> f = () => z;
                n += f();
            }
        } while (n < 5 && c);
        return n;
    }
    static int N(object o)
    {
        /*@h*/if (o is int v and > 3)
        {
            L(v);
        }
        else
        {
            return o is string s ? s.Length : -1;
        }
        return v;
    }
    static void Main()
    {
        L(F(new B3 { v = true })); L(F(new B3())); L(G(true)); L(G(false)); L(H(null)); L(H(true)); L(H(false));
        L(I(true, true)); L(I(false, true)); L(J(true, false)); L(J(false, false)); L(K(new[] { 1, 2, 3 }, true)); L(K(new[] { 1, 2, 3 }, false));
        L(M(true)); L(M(false)); L(N(5)); L(N(1)); L(N("abc"));
    }
}
