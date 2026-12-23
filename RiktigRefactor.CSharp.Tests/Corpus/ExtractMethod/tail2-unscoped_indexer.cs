// ATTACK a Extracted9
using System;
ref struct W
{
    ref readonly int r;
    public W(in int x) { r = ref x; }
    public void Dispose() => Console.WriteLine("disposed " + r);
}
struct S { public int V; [System.Diagnostics.CodeAnalysis.UnscopedRef] public W this[int i] => new W(in V); }
class P
{
    static int F(int x)
    {
        var s = new S(); using var w = s[0];
        /*[a*/s.V = x + 8; if (x > 0) return s.V; return 0;/*]a*/
    }
    static void Main() => Console.WriteLine(F(1));
}
