// ATTACK a Extracted9
using System;
ref struct W
{
    ref readonly int r;
    public W(in int x) { r = ref x; }
    public void Dispose() => Console.WriteLine("disposed " + r);
}
struct S { public int V; [System.Diagnostics.CodeAnalysis.UnscopedRef] public void Deconstruct(out W a, out int b) { a = new W(in V); b = 0; } }
class P
{
    static int F(int x)
    {
        var s = new S(); var (w, _) = s; using var u = w;
        /*[a*/s.V = x + 8; if (x > 0) return s.V; return 0;/*]a*/
    }
    static void Main() => Console.WriteLine(F(1));
}
