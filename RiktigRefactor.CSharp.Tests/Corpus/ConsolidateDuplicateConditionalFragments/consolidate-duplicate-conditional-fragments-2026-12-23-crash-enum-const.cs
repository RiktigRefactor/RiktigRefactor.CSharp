// ATTACK a -
using System;
class B { public int V; public B(Func<int> f) { V = f(); } public B() { } }
enum E { A = 1 } class Q { public static int M(bool c)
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
    } }
class P
{
    static void Main()
    {
        foreach (var c in new[] { true, false }) { Console.WriteLine(Q.M(c) + (int)E.A); }
    }
}
