// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK d second
// ATTACK e second
// ATTACK f second
// ATTACK g second
// ATTACK h second
using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Diagnostics.CodeAnalysis;
struct S
{
    public int F;
    [UnscopedRef] public ref int Ref() => ref F;
    [UnscopedRef] public Span<int> AsSpan() => MemoryMarshal.CreateSpan(ref F, 1);
    [UnscopedRef] public ref int Prop => ref F;
}
static class X
{
    public static ref int Self(this ref int v) => ref v;
    public static ref readonly int Id(in int v) => ref v;
}
class P
{
    static void A()
    {
        int x = 0;
        ref readonly int r = ref X.Id(x);
        /*@a*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(r);
    }
    static void B()
    {
        int x = 0;
        ReadOnlySpan<int> one = new(in x);
        /*@b*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(one[0]);
    }
    static void C()
    {
        S x = default;
        ref int r = ref x.F;
        /*@c*/x = new S { F = 2 };
        Console.WriteLine(x.F);
        Console.WriteLine(r);
    }
    static void D()
    {
        S x = default;
        ref int r = ref x.Ref();
        /*@d*/x = new S { F = 2 };
        Console.WriteLine(x.F);
        Console.WriteLine(r);
    }
    static void E()
    {
        S x = default;
        Span<int> r = x.AsSpan();
        /*@e*/x = new S { F = 2 };
        Console.WriteLine(x.F);
        Console.WriteLine(r[0]);
    }
    static void F()
    {
        S x = default;
        ref int r = ref x.Prop;
        /*@f*/x = new S { F = 2 };
        Console.WriteLine(x.F);
        Console.WriteLine(r);
    }
    static void G()
    {
        int x = 0;
        ref int r = ref x.Self();
        /*@g*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(r);
    }
    static unsafe void H()
    {
        int x = 0;
        int* p = (int*)Unsafe.AsPointer(ref x);
        /*@h*/x = 2;
        Console.WriteLine(x);
        Console.WriteLine(*p);
    }
    static void Main() { A(); B(); C(); D(); E(); F(); G(); H(); }
}
