// ATTACK m0 -
// ATTACK m1 -
// ATTACK m2 -
// ATTACK m3 -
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
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
unsafe class P
{
    static int* saved;
    static int dummy;
    static void Stash(out int x) { x = 1; fixed (int* p = &x) saved = p; }
    static void StashIn(in int x) { fixed (int* p = &x) saved = p; }
    static void StashRR(ref readonly int x) { fixed (int* p = &x) saved = p; }
    static void StashP(int* p) { saved = p; }
    static unsafe void M0(int v)
    {
        int* p = &v;
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            *p = 2;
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
            int* p = &v; *p = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static unsafe void M2(int v)
    {
        var tr = __makeref(v);
        /*@m2*/if (v == 1)
        {
            Console.WriteLine("M2 first");
            __refvalue(tr, int) = 2;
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
            var tr = __makeref(v); __refvalue(tr, int) = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
        
    }
    static unsafe void M4(int v)
    {
        Stash(out v); 
        /*@m4*/if (v == 1)
        {
            Console.WriteLine("M4 first");
            *saved = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
        
    }
    static unsafe void M5(int v)
    {
        StashIn(v);
        /*@m5*/if (v == 1)
        {
            Console.WriteLine("M5 first");
            *saved = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M5 second");
        }
        
    }
    static unsafe void M6(int v)
    {
        StashRR(v);
        /*@m6*/if (v == 1)
        {
            Console.WriteLine("M6 first");
            *saved = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M6 second");
        }
        
    }
    static unsafe void M7(int v)
    {
        int w = 0; int* p = &w;
        /*@m7*/if (v == 1)
        {
            Console.WriteLine("M7 first");
            p[0] = 2;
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
            *(&v) = 2;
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
            (&v)[0] = 2;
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
            fixed (int* p = &Unsafe.AsRef(in v)) *p = 2;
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
            Unsafe.Write(Unsafe.AsPointer(ref v), 2);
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
            Unsafe.Write(&v, 2);
        }
        if (v == 2)
        {
            Console.WriteLine("M12 second");
        }
        
    }
    static unsafe void M13(int v)
    {
        StashP(&v);
        /*@m13*/if (v == 1)
        {
            Console.WriteLine("M13 first");
            *saved = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M13 second");
        }
        
    }
    static unsafe void M14(int v)
    {
        var pp = (nint)(&v);
        /*@m14*/if (v == 1)
        {
            Console.WriteLine("M14 first");
            *(int*)pp = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M14 second");
        }
        
    }
    static unsafe void M15(int v)
    {
        
        /*@m15*/if (v == 1)
        {
            Console.WriteLine("M15 first");
            int** q = stackalloc int*[1]; q[0] = &v; *q[0] = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M15 second");
        }
        
    }
    static unsafe void M16(int v)
    {
        void* p = &v;
        /*@m16*/if (v == 1)
        {
            Console.WriteLine("M16 first");
            *(int*)p = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M16 second");
        }
        
    }
    static unsafe void M17(int v)
    {
        var s = sizeof(int) + (int)(nint)(&v) * 0;
        /*@m17*/if (v == 1)
        {
            Console.WriteLine("M17 first");
            *saved = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M17 second");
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
        foreach (var x in new int[] { 1 }) M12(x);
        foreach (var x in new int[] { 1 }) M13(x);
        foreach (var x in new int[] { 1 }) M14(x);
        foreach (var x in new int[] { 1 }) M15(x);
        foreach (var x in new int[] { 1 }) M16(x);
        foreach (var x in new int[] { 1 }) M17(x);
    }
}
