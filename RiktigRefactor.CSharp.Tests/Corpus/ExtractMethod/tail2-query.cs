// ATTACK a Extracted9
using System;
ref struct W
{
    ref readonly int r;
    public W(in int x) { r = ref x; }
    public void Dispose() => Console.WriteLine("disposed " + r);
}
static class M { public static W Select(this in int x, Func<int, int> f) => new(in x); }
class P
{
    static int F(int x)
    {
        using var w = from v in x select v;
        /*[a*/x = 9; if (x > 0) return x; return 0;/*]a*/
    }
    static void Main() => Console.WriteLine(F(1));
}
