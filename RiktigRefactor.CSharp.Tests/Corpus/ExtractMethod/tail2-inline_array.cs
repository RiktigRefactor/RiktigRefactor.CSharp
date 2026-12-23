// ATTACK a Extracted9
using System;
ref struct W
{
    ref readonly int r;
    public W(in int x) { r = ref x; }
    public void Dispose() => Console.WriteLine("disposed " + r);
}
[System.Runtime.CompilerServices.InlineArray(2)] struct B { int e; } ref struct C { public Span<int> S; public C(Span<int> s) { S = s; } public void Dispose() => Console.WriteLine("disposed " + S[0]); }
class P
{
    static int F(int x)
    {
        var b = new B(); using var w = new C(b);
        /*[a*/b[0] = x + 8; if (x > 0) return b[0]; return 0;/*]a*/
    }
    static void Main() => Console.WriteLine(F(1));
}
