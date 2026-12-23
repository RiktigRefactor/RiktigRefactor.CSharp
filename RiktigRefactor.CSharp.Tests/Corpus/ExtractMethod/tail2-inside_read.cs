// ATTACK a Extracted9
using System;
ref struct W
{
    ref readonly int r;
    public W(in int x) { r = ref x; }
    public int V => r;
    public void Dispose() => Console.WriteLine("disposed " + r);
}
ref struct C { public W R; public static implicit operator C(in int x) => new C { R = new W(in x) }; public void Dispose() => R.Dispose(); } 
class P
{
    static int F(int x)
    {
        C w = x;
        /*[a*/x = 9; Console.WriteLine(w.R.V); if (x > 0) return x; return 0;/*]a*/
    }
    static void Main() => Console.WriteLine(F(1));
}
