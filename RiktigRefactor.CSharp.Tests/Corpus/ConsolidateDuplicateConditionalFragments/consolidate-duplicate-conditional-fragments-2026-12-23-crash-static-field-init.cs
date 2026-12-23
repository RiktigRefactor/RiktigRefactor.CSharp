// ATTACK a -
using System;
class B { public int V; public B(Func<int> f) { V = f(); } public B() { } }
class Q { public static bool c = true; public static int V = new Func<int>(() =>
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
    })(); }
class P
{
    static void Main()
    {
        foreach (var c in new[] { true, false }) { Console.WriteLine(Q.V); }
    }
}
