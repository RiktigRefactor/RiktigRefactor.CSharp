// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
// ATTACK i Extracted
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
[InlineArray(4)] struct Buf { int e0; }
struct S
{
    public int x;
    [UnscopedRef] public Span<int> AsSpan() => MemoryMarshal.CreateSpan(ref x, 1);
    [UnscopedRef] public ref int Ref => ref x;
}
unsafe struct F { public fixed int a[4]; public int y; }
static class X { public static Span<int> Sp(this ref S s) => MemoryMarshal.CreateSpan(ref s.x, 1); }
unsafe class P
{
    static int* ptr;
    static int Poke() { *ptr += 10; return 0; }
    static void Main()
    {
        Buf buf = default; Span<int> sp = buf;
        /*[a*/buf[0] = 5;/*]a*/
        Console.WriteLine(sp[0]);
        Buf buf2 = default; var sl = buf2[1..3];
        /*[b*/buf2[1] = 6;/*]b*/
        Console.WriteLine(sl[0]);
        S s = default; var sp2 = s.AsSpan();
        /*[c*/s.x = 7;/*]c*/
        Console.WriteLine(sp2[0]);
        S s3 = default; var sp3 = s3.Sp();
        /*[d*/s3.x = 8;/*]d*/
        Console.WriteLine(sp3[0]);
        F f = default; int* p = f.a;
        /*[e*/f.a[0] = 9;/*]e*/
        Console.WriteLine(p[0]);
        F f2 = default; ptr = f2.a;
        Console.WriteLine(/*[f*/Poke() + f2.a[0]/*]f*/);
        F f3 = default; ptr = f3.a;
        /*[g*/Poke(); Console.WriteLine(f3.a[0]);/*]g*/
        Buf buf4 = default; ReadOnlySpan<int> ro = buf4;
        /*[h*/buf4 = default; buf4[2] = 3;/*]h*/
        Console.WriteLine(ro[2]);
        S s5 = default; ref int r5 = ref s5.Ref;
        /*[i*/s5.x = 11;/*]i*/
        Console.WriteLine(r5);
    }
}
