// ATTACK a -
using System;
class B { public int V; public B(Func<int> f) { V = f(); } public B() { } }
class Q { public static explicit operator int(Q q) { bool c = q.c;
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
    } } public bool c; }
class P
{
    static void Main()
    {
        foreach (var c in new[] { true, false }) { Console.WriteLine((int)new Q { c = c }); }
    }
}
