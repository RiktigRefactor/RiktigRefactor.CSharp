// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK d second
// ATTACK e second
// ATTACK f second
// ATTACK g second
using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
[InlineArray(2)]
struct Buf { int e; }
unsafe struct Fixed { public fixed int A[2]; }
ref struct Holder { public ref int R; public Holder(ref int r) { R = ref r; } }
ref struct RHolder { public ref readonly int R; public RHolder(in int r) { R = ref r; } }
class P
{
    static Buf Make(int v) { Buf b = default; b[0] = v; return b; }
    static void A()
    {
        Buf x = default;
        Span<int> s = x;
        /*@a*/x = Make(7);
        Console.WriteLine(x[0]);
        Console.WriteLine(s[0]);
    }
    static void B()
    {
        Buf x = default;
        ref int r = ref x[0];
        /*@b*/x = Make(7);
        Console.WriteLine(x[0]);
        Console.WriteLine(r);
    }
    static unsafe void C()
    {
        Fixed x = default;
        int* p = x.A;
        Fixed y = default; y.A[0] = 7;
        /*@c*/x = y;
        Console.WriteLine(x.A[0]);
        Console.WriteLine(p[0]);
    }
    static void D()
    {
        int x = 0;
        var h = new Holder(ref x);
        /*@d*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(h.R);
    }
    static void E()
    {
        int x = 0;
        var h = new RHolder(x);
        /*@e*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(h.R);
    }
    static void F()
    {
        int x = 0;
        var h = new Holder { R = ref x };
        /*@f*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(h.R);
    }
    static void G()
    {
        Buf x = default;
        foreach (ref int e in x)
        {
            /*@g*/x = Make(7);
            Console.WriteLine(x[0]);
            Console.WriteLine(e);
            break;
        }
    }
    static void Main() { A(); B(); C(); D(); E(); F(); G(); }
}
