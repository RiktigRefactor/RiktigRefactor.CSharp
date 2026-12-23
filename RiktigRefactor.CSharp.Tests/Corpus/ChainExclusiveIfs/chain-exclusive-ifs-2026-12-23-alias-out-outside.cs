// ATTACK m0 -
// ATTACK m1 -
// ATTACK m2 -
// ATTACK m3 -
// ATTACK m4 -
// ATTACK m5 -
// ATTACK m6 -
// ATTACK m7 -
// ATTACK m8 -
// ATTACK m9 -
// ATTACK m10 -
// ATTACK m11 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
ref struct RS { public ref int R; public RS(ref int r) { R = ref r; } public RS([UnscopedRef] out int r, int k) { r = 1; R = ref r; } }
class P
{
    delegate RS D([UnscopedRef] out int x);
    static D d = G<int>;
    static RS Id(RS r) => r;
    static RS G<T>([UnscopedRef] out int x) where T : allows ref struct { x = 1; return new RS(ref x); }
    static ref int H([UnscopedRef] out int x) { x = 1; return ref x; }
    static Span<int> SpanOf([UnscopedRef] out int x) { x = 1; return new Span<int>(ref x); }
    static void M0(int v)
    {
        var rs = G<RS>(out v);
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            rs.R = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void M1(int v)
    {
        ref int r = ref H(out v);
        /*@m1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
            r = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static void M2(int v)
    {
        var rs = new RS(out v, 0);
        /*@m2*/if (v == 1)
        {
            Console.WriteLine("M2 first");
            rs.R = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
        
    }
    static void M3(int v)
    {
        var sp = SpanOf(out v);
        /*@m3*/if (v == 1)
        {
            Console.WriteLine("M3 first");
            sp[0] = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
        
    }
    static void M4(int v)
    {
        H(out v);
        /*@m4*/if (v == 1)
        {
            Console.WriteLine("M4 first");
            Console.WriteLine("plain");
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
        
    }
    static void M5(int v)
    {
        ref int t = ref new RS(out v, 0).R;
        /*@m5*/if (v == 1)
        {
            Console.WriteLine("M5 first");
            t = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M5 second");
        }
        
    }
    static void M6(int v)
    {
        RS rs = new(out v, 0);
        /*@m6*/if (v == 1)
        {
            Console.WriteLine("M6 first");
            rs.R = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M6 second");
        }
        
    }
    static void M7(int v)
    {
        var sp = SpanOf(out v)[..1];
        /*@m7*/if (v == 1)
        {
            Console.WriteLine("M7 first");
            sp[0] = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M7 second");
        }
        
    }
    static void M8(int v)
    {
        ReadOnlySpan<int> sp = SpanOf(out v);
        /*@m8*/if (v == 1)
        {
            Console.WriteLine("M8 first");
            Unsafe.AsRef(in sp[0]) = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M8 second");
        }
        
    }
    static void M9(int v)
    {
        var e = SpanOf(out v).GetEnumerator(); e.MoveNext();
        /*@m9*/if (v == 1)
        {
            Console.WriteLine("M9 first");
            e.Current = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M9 second");
        }
        
    }
    static void M10(int v)
    {
        var rs = d(out v);
        /*@m10*/if (v == 1)
        {
            Console.WriteLine("M10 first");
            rs.R = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M10 second");
        }
        
    }
    static void M11(int v)
    {
        var rs = Id(G<RS>(out v));
        /*@m11*/if (v == 1)
        {
            Console.WriteLine("M11 first");
            rs.R = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M11 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new int[] { 1 }) M0(x);
        foreach (var x in new int[] { 1 }) M1(x);
        foreach (var x in new int[] { 1 }) M2(x);
        foreach (var x in new int[] { 1 }) M3(x);
        foreach (var x in new int[] { 1 }) M4(x);
        foreach (var x in new int[] { 1 }) M5(x);
        foreach (var x in new int[] { 1 }) M6(x);
        foreach (var x in new int[] { 1 }) M7(x);
        foreach (var x in new int[] { 1 }) M8(x);
        foreach (var x in new int[] { 1 }) M9(x);
        foreach (var x in new int[] { 1 }) M10(x);
        foreach (var x in new int[] { 1 }) M11(x);
    }
}
