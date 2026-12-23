// ATTACK m0 -
// ATTACK m4 -
// ATTACK m8 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
unsafe class P
{
    static int* saved;
    static int sink;
    delegate void D(out int x);
    static void Stash(out int x) { x = 1; fixed (int* p = &x) saved = p; }
    static void Stash2(out int x) { x = 1; saved = (int*)Unsafe.AsPointer(ref x); }
    static void Stash3<T>(out T x, T y) where T : unmanaged { x = y; fixed (T* p = &x) saved = (int*)p; }
    static bool TryStash(string s, out int x) { x = int.Parse(s); fixed (int* p = &x) saved = p; return true; }
    class C { public C() { } public C(out int x) { x = 1; fixed (int* p = &x) saved = p; } public void Deconstruct(out int a, out int b) { a = 1; b = 0; fixed (int* p = &a) saved = p; } }
    static unsafe void M0(int v)
    {
        delegate*<out int, void> f = &Stash; f(out v);
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            *saved = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static unsafe void M1(int v)
    {
        Stash2(out v);
        /*@m1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
            *saved = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static unsafe void M2(int v)
    {
        D d = Stash; d(out v);
        /*@m2*/if (v == 1)
        {
            Console.WriteLine("M2 first");
            *saved = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
        
    }
    static unsafe void M3(int v)
    {
        new C(out v);
        /*@m3*/if (v == 1)
        {
            Console.WriteLine("M3 first");
            *saved = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
        
    }
    static unsafe void M4(int v)
    {
        (v, var w) = new C();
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
        Stash3(out v, 1);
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
        if (!TryStash("1", out v)) return;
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
        Stash(out v); v = 1;
        /*@m7*/if (v == 1)
        {
            Console.WriteLine("M7 first");
            *saved = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M7 second");
        }
        
    }
    static unsafe void M8(int v)
    {
        Stash(out int w); v = w;
        /*@m8*/if (v == 1)
        {
            Console.WriteLine("M8 first");
            *saved = 2;
        }
        if (v == 2)
        {
            Console.WriteLine("M8 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new int[] { 1, 1 }) M0(x);
        foreach (var x in new int[] { 1, 1 }) M1(x);
        foreach (var x in new int[] { 1, 1 }) M2(x);
        foreach (var x in new int[] { 1, 1 }) M3(x);
        foreach (var x in new int[] { 1, 1 }) M4(x);
        foreach (var x in new int[] { 1, 1 }) M5(x);
        foreach (var x in new int[] { 1, 1 }) M6(x);
        foreach (var x in new int[] { 1, 1 }) M7(x);
        foreach (var x in new int[] { 1, 1 }) M8(x);
    }
}
