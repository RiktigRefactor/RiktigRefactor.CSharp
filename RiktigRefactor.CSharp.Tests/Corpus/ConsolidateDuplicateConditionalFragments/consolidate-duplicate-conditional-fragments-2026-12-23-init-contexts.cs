// ATTACK a -
// ATTACK b -
// ATTACK g -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void T(object? o) => Console.WriteLine(o);

    static int Fn(Func<int> f) => f();
    static Func<bool, int> f1 = c =>
    {
        int r = 0;
        /*@a*/if (c)
        {
            r += 1;
            return r;
        }
        else
        {
            r += 2;
            return r;
        }
    };
    static Func<bool, int> f2 { get; } = delegate (bool c)
    {
        int r = 0;
        /*@b*/if (c)
        {
            r += 1;
            return r;
        }
        else
        {
            r += 2;
            return r;
        }
    };
    class B { public int V; public B(Func<int> f) { V = f(); } }
    class Q(bool c) : B(() =>
    {
        int r = 0;
        /*@g*/if (c)
        {
            r += 1;
            return r;
        }
        else
        {
            r += 2;
            return r;
        }
    });
    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        T(f1(c)); T(f2(c)); T(new Q(c).V);
        var e = from v in new[] { 1, 2 } select Fn(() =>
        {
            int r = v;
            /*@d*/if (c)
            {
                r += 1;
                return r;
            }
            else
            {
                r += 2;
                return r;
            }
        });
        foreach (var v in e) T(v);
        T(c switch { true => Fn(() =>
        {
            int r = 0;
            /*@e*/if (c)
            {
                r += 1;
                return r;
            }
            else
            {
                r += 2;
                return r;
            }
        }), _ => 9 });
        int Loc(bool c2)
        {
            int r = 0;
            /*@f*/if (c2)
            {
                r += 1;
                return r;
            }
            else
            {
                r += 2;
                return r;
            }
        }
        T(Loc(c));
    }
}
