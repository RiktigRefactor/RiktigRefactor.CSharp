// ATTACK a Extracted9
using System;
ref struct W
{
    ref readonly int r;
    public W(in int x) { r = ref x; }
    public void Dispose() => Console.WriteLine("disposed " + r);
}
static class M { public static W Of(this in int x) => new(in x); }
class P
{
    static int F(int x)
    {
        using var w = x.Of();
        /*[a*/x = 9; if (x > 0) return x; return 0;/*]a*/
    }
    static void Main() => Console.WriteLine(F(1));
}
