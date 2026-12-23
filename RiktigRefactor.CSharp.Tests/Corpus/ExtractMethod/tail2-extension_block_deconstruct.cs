// ATTACK a Extracted9
using System;
ref struct W
{
    ref readonly int r;
    public W(in int x) { r = ref x; }
    public void Dispose() => Console.WriteLine("disposed " + r);
}
static class M { extension(in int x) { public void Deconstruct(out W a, out int b) { a = new W(in x); b = 0; } } }
class P
{
    static int F(int x)
    {
        var (w, _) = x; using var u = w;
        /*[a*/x = 9; if (x > 0) return x; return 0;/*]a*/
    }
    static void Main() => Console.WriteLine(F(1));
}
