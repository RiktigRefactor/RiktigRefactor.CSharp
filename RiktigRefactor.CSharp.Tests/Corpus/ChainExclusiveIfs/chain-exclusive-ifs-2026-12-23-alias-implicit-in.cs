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
// ATTACK m12 -
// ATTACK m13 -
// ATTACK m14 -
// ATTACK m15 -
// ATTACK m16 -
// ATTACK m17 -
// ATTACK m18 -
// ATTACK m19 -
// ATTACK m20 -
// ATTACK m21 -
// ATTACK m22 -
// ATTACK m23 -
// ATTACK m24 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
static class X { public static void XIn(this in int x) { Unsafe.AsRef(in x) = 2; } public static void XRef(this ref int x) { x = 2; } }
unsafe class P
{
    static void W(in int x) { Unsafe.AsRef(in x) = 2; }
    static void WR(ref readonly int x) { Unsafe.AsRef(in x) = 2; }
    static ref readonly int RR(in int x) => ref x;
    delegate void DIn(in int x);
    class CI { public CI(in int x) { Unsafe.AsRef(in x) = 2; } public CI() { } public int this[in int x] { get { Unsafe.AsRef(in x) = 2; return 0; } } public void Add(in int x) { Unsafe.AsRef(in x) = 2; } }
    class CL : System.Collections.IEnumerable { public void Add(in int x) { Unsafe.AsRef(in x) = 2; } public System.Collections.IEnumerator GetEnumerator() => throw new Exception(); }
    struct S { public static int operator +(in int a, S b) { Unsafe.AsRef(in a) = 2; return 0; } public static implicit operator S(in int a) { Unsafe.AsRef(in a) = 2; return default; } public static bool operator <(in int a, S b) { Unsafe.AsRef(in a) = 2; return false; } public static bool operator >(in int a, S b) => false; }
    static void WG<T>(in T x) { Unsafe.AsRef(in x) = (T)(object)2; }
    static unsafe void M0(int v)
    {
        
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            W(v);
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static unsafe void M1(int v)
    {
        
        /*@m1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
            WR(v);
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static unsafe void M2(int v)
    {
        
        /*@m2*/if (v == 1)
        {
            Console.WriteLine("M2 first");
            Unsafe.AsRef(v) = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
        
    }
    static unsafe void M3(int v)
    {
        
        /*@m3*/if (v == 1)
        {
            Console.WriteLine("M3 first");
            Unsafe.AsRef(in RR(v)) = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
        
    }
    static unsafe void M4(int v)
    {
        DIn d = W;
        /*@m4*/if (v == 1)
        {
            Console.WriteLine("M4 first");
            d(v);
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
        
    }
    static unsafe void M5(int v)
    {
        
        /*@m5*/if (v == 1)
        {
            Console.WriteLine("M5 first");
            new CI(v);
        }
        if (v == 2)
        {
            Console.WriteLine("M5 second");
        }
        
    }
    static unsafe void M6(int v)
    {
        
        /*@m6*/if (v == 1)
        {
            Console.WriteLine("M6 first");
            _ = new CI()[v];
        }
        if (v == 2)
        {
            Console.WriteLine("M6 second");
        }
        
    }
    static unsafe void M7(int v)
    {
        
        /*@m7*/if (v == 1)
        {
            Console.WriteLine("M7 first");
            new CI().Add(v);
        }
        if (v == 2)
        {
            Console.WriteLine("M7 second");
        }
        
    }
    static unsafe void M8(int v)
    {
        
        /*@m8*/if (v == 1)
        {
            Console.WriteLine("M8 first");
            _ = v + new S();
        }
        if (v == 2)
        {
            Console.WriteLine("M8 second");
        }
        
    }
    static unsafe void M9(int v)
    {
        
        /*@m9*/if (v == 1)
        {
            Console.WriteLine("M9 first");
            S s = v;
        }
        if (v == 2)
        {
            Console.WriteLine("M9 second");
        }
        
    }
    static unsafe void M10(int v)
    {
        
        /*@m10*/if (v == 1)
        {
            Console.WriteLine("M10 first");
            _ = v < new S();
        }
        if (v == 2)
        {
            Console.WriteLine("M10 second");
        }
        
    }
    static unsafe void M11(int v)
    {
        
        /*@m11*/if (v == 1)
        {
            Console.WriteLine("M11 first");
            _ = new CL { v };
        }
        if (v == 2)
        {
            Console.WriteLine("M11 second");
        }
        
    }
    static unsafe void M12(int v)
    {
        
        /*@m12*/if (v == 1)
        {
            Console.WriteLine("M12 first");
            MemoryMarshal.CreateReadOnlySpan(v, 1);
        }
        if (v == 2)
        {
            Console.WriteLine("M12 second");
        }
        
    }
    static unsafe void M13(int v)
    {
        
        /*@m13*/if (v == 1)
        {
            Console.WriteLine("M13 first");
            ref readonly int r = ref RR(v); Unsafe.AsRef(in r) = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M13 second");
        }
        
    }
    static unsafe void M14(int v)
    {
        
        /*@m14*/if (v == 1)
        {
            Console.WriteLine("M14 first");
            delegate*<in int, void> f = &W; f(v);
        }
        if (v == 2)
        {
            Console.WriteLine("M14 second");
        }
        
    }
    static unsafe void M15(int v)
    {
        Action a = () => W(v);
        /*@m15*/if (v == 1)
        {
            Console.WriteLine("M15 first");
            a();
        }
        if (v == 2)
        {
            Console.WriteLine("M15 second");
        }
        
    }
    static unsafe void M16(int v)
    {
        void L() { W(v); }
        /*@m16*/if (v == 1)
        {
            Console.WriteLine("M16 first");
            L();
        }
        if (v == 2)
        {
            Console.WriteLine("M16 second");
        }
        
    }
    static unsafe void M17(int v)
    {
        
        /*@m17*/if (v == 1)
        {
            Console.WriteLine("M17 first");
            _ = (S)v;
        }
        if (v == 2)
        {
            Console.WriteLine("M17 second");
        }
        
    }
    static unsafe void M18(int v)
    {
        
        /*@m18*/if (v == 1)
        {
            Console.WriteLine("M18 first");
            ref readonly int r = ref v; Unsafe.AsRef(in r) = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M18 second");
        }
        
    }
    static unsafe void M19(int v)
    {
        
        /*@m19*/if (v == 1)
        {
            Console.WriteLine("M19 first");
            W(in v);
        }
        if (v == 2)
        {
            Console.WriteLine("M19 second");
        }
        
    }
    static unsafe void M20(int v)
    {
        
        /*@m20*/if (v == 1)
        {
            Console.WriteLine("M20 first");
            ReadOnlySpan<int> sp = new(in v); Unsafe.AsRef(in sp[0]) = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M20 second");
        }
        
    }
    static unsafe void M21(int v)
    {
        
        /*@m21*/if (v == 1)
        {
            Console.WriteLine("M21 first");
            v.XIn();
        }
        if (v == 2)
        {
            Console.WriteLine("M21 second");
        }
        
    }
    static unsafe void M22(int v)
    {
        
        /*@m22*/if (v == 1)
        {
            Console.WriteLine("M22 first");
            v.XRef();
        }
        if (v == 2)
        {
            Console.WriteLine("M22 second");
        }
        
    }
    static unsafe void M23(int v)
    {
        
        /*@m23*/if (v == 1)
        {
            Console.WriteLine("M23 first");
            WG(v);
        }
        if (v == 2)
        {
            Console.WriteLine("M23 second");
        }
        
    }
    static unsafe void M24(int v)
    {
        
        /*@m24*/if (v == 1)
        {
            Console.WriteLine("M24 first");
            CL cl = [v];
        }
        if (v == 2)
        {
            Console.WriteLine("M24 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new int[] { 0, 1, 2 }) M0(x);
        foreach (var x in new int[] { 0, 1, 2 }) M1(x);
        foreach (var x in new int[] { 0, 1, 2 }) M2(x);
        foreach (var x in new int[] { 0, 1, 2 }) M3(x);
        foreach (var x in new int[] { 0, 1, 2 }) M4(x);
        foreach (var x in new int[] { 0, 1, 2 }) M5(x);
        foreach (var x in new int[] { 0, 1, 2 }) M6(x);
        foreach (var x in new int[] { 0, 1, 2 }) M7(x);
        foreach (var x in new int[] { 0, 1, 2 }) M8(x);
        foreach (var x in new int[] { 0, 1, 2 }) M9(x);
        foreach (var x in new int[] { 0, 1, 2 }) M10(x);
        foreach (var x in new int[] { 0, 1, 2 }) M11(x);
        foreach (var x in new int[] { 0, 1, 2 }) M12(x);
        foreach (var x in new int[] { 0, 1, 2 }) M13(x);
        foreach (var x in new int[] { 0, 1, 2 }) M14(x);
        foreach (var x in new int[] { 0, 1, 2 }) M15(x);
        foreach (var x in new int[] { 0, 1, 2 }) M16(x);
        foreach (var x in new int[] { 0, 1, 2 }) M17(x);
        foreach (var x in new int[] { 0, 1, 2 }) M18(x);
        foreach (var x in new int[] { 0, 1, 2 }) M19(x);
        foreach (var x in new int[] { 0, 1, 2 }) M20(x);
        foreach (var x in new int[] { 0, 1, 2 }) M21(x);
        foreach (var x in new int[] { 0, 1, 2 }) M22(x);
        foreach (var x in new int[] { 0, 1, 2 }) M23(x);
        foreach (var x in new int[] { 0, 1, 2 }) M24(x);
    }
}
