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
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
enum E { Z, A, B }
static class X
{
    extension(E)
    {
        public static E operator -(in E a) { Unsafe.AsRef(in a) = E.B; return a; }
        public static bool operator !(in E a) { Unsafe.AsRef(in a) = E.B; return false; }
        public static int operator *(in E a, int b) { Unsafe.AsRef(in a) = E.B; return 0; }
        public static int operator %(in E a, in E b) { Unsafe.AsRef(in a) = E.B; return 0; }
    }
    public static System.Collections.Generic.IEnumerable<int> Select(this in E x, Func<int, int> f) { Unsafe.AsRef(in x) = E.B; return new int[0]; }
    public static System.Collections.Generic.IEnumerator<int> GetEnumerator(this in E x) { Unsafe.AsRef(in x) = E.B; return System.Linq.Enumerable.Empty<int>().GetEnumerator(); }
    public static System.Collections.Generic.IAsyncEnumerator<int> GetAsyncEnumerator(this in E x) { Unsafe.AsRef(in x) = E.B; return null!; }
    public static System.Runtime.CompilerServices.TaskAwaiter GetAwaiter(this in E x) { Unsafe.AsRef(in x) = E.B; return System.Threading.Tasks.Task.CompletedTask.GetAwaiter(); }
    public static void Deconstruct(this in E x, out int a, out int b) { Unsafe.AsRef(in x) = E.B; a = b = 0; }
    public static void Add(this in E x, int y) { Unsafe.AsRef(in x) = E.B; }
    extension(in E x) { public int Length { get { Unsafe.AsRef(in x) = E.B; return 0; } } public int Count => 0; }
}
class P
{
    static void M0(E v)
    {
        
        /*@m0*/if (v == E.A)
        {
            Console.WriteLine("M0 first");
            _ = -v;
        }
        if (v == E.B)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void M1(E v)
    {
        
        /*@m1*/if (v == E.A)
        {
            Console.WriteLine("M1 first");
            _ = !v;
        }
        if (v == E.B)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static void M2(E v)
    {
        
        /*@m2*/if (v == E.A)
        {
            Console.WriteLine("M2 first");
            _ = v * 3;
        }
        if (v == E.B)
        {
            Console.WriteLine("M2 second");
        }
        
    }
    static void M3(E v)
    {
        
        /*@m3*/if (v == E.A)
        {
            Console.WriteLine("M3 first");
            _ = v % v;
        }
        if (v == E.B)
        {
            Console.WriteLine("M3 second");
        }
        
    }
    static void M4(E v)
    {
        
        /*@m4*/if (v == E.A)
        {
            Console.WriteLine("M4 first");
            var q = from x in v select x;
        }
        if (v == E.B)
        {
            Console.WriteLine("M4 second");
        }
        
    }
    static void M5(E v)
    {
        
        /*@m5*/if (v == E.A)
        {
            Console.WriteLine("M5 first");
            foreach (var x in v) { }
        }
        if (v == E.B)
        {
            Console.WriteLine("M5 second");
        }
        
    }
    static void M6(E v)
    {
        
        /*@m6*/if (v == E.A)
        {
            Console.WriteLine("M6 first");
            int[] a = [..v];
        }
        if (v == E.B)
        {
            Console.WriteLine("M6 second");
        }
        
    }
    static void M7(E v)
    {
        
        /*@m7*/if (v == E.A)
        {
            Console.WriteLine("M7 first");
            _ = v is (0, 0);
        }
        if (v == E.B)
        {
            Console.WriteLine("M7 second");
        }
        
    }
    static void M8(E v)
    {
        
        /*@m8*/if (v == E.A)
        {
            Console.WriteLine("M8 first");
            _ = v is { Length: 0 };
        }
        if (v == E.B)
        {
            Console.WriteLine("M8 second");
        }
        
    }
    static void M9(E v)
    {
        
        /*@m9*/if (v == E.A)
        {
            Console.WriteLine("M9 first");
            _ = v switch { { Length: 1 } => 1, _ => 0 };
        }
        if (v == E.B)
        {
            Console.WriteLine("M9 second");
        }
        
    }
    static void M10(E v)
    {
        
        /*@m10*/if (v == E.A)
        {
            Console.WriteLine("M10 first");
            switch (v) { case (1, 1): break; }
        }
        if (v == E.B)
        {
            Console.WriteLine("M10 second");
        }
        
    }
    static void M11(E v)
    {
        
        /*@m11*/if (v == E.A)
        {
            Console.WriteLine("M11 first");
            _ = v is var (a, b);
        }
        if (v == E.B)
        {
            Console.WriteLine("M11 second");
        }
        
    }
    static void M12(E v)
    {
        
        /*@m12*/if (v == E.A)
        {
            Console.WriteLine("M12 first");
            _ = v is E.A and { Length: 0 };
        }
        if (v == E.B)
        {
            Console.WriteLine("M12 second");
        }
        
    }
    static void M13(E v)
    {
        
        /*@m13*/if (v == E.A)
        {
            Console.WriteLine("M13 first");
            if (v is { Count: 0 } or { Length: 0 }) { }
        }
        if (v == E.B)
        {
            Console.WriteLine("M13 second");
        }
        
    }
    static void M14(E v)
    {
        
        /*@m14*/if (v == E.A)
        {
            Console.WriteLine("M14 first");
            _ = (v, 1) is ({ Length: 0 }, 1);
        }
        if (v == E.B)
        {
            Console.WriteLine("M14 second");
        }
        
    }
    static void M15(E v)
    {
        
        /*@m15*/if (v == E.A)
        {
            Console.WriteLine("M15 first");
            _ = new[] { v } is [{ Length: 0 }];
        }
        if (v == E.B)
        {
            Console.WriteLine("M15 second");
        }
        
    }
    static void M16(E v)
    {
        
        /*@m16*/if (v == E.A)
        {
            Console.WriteLine("M16 first");
            _ = v is not { Length: 5 };
        }
        if (v == E.B)
        {
            Console.WriteLine("M16 second");
        }
        
    }
    static void M17(E v)
    {
        
        /*@m17*/if (v == E.A)
        {
            Console.WriteLine("M17 first");
            _ = v is { Length: var len };
        }
        if (v == E.B)
        {
            Console.WriteLine("M17 second");
        }
        
    }
    static void M18(E v)
    {
        
        /*@m18*/if (v == E.A)
        {
            Console.WriteLine("M18 first");
            if (!v) { }
        }
        if (v == E.B)
        {
            Console.WriteLine("M18 second");
        }
        
    }
    static void M19(E v)
    {
        
        /*@m19*/if (v == E.A)
        {
            Console.WriteLine("M19 first");
            _ = v is { };
        }
        if (v == E.B)
        {
            Console.WriteLine("M19 second");
        }
        
    }
    static void M20(E v)
    {
        
        /*@m20*/if (v == E.A)
        {
            Console.WriteLine("M20 first");
            _ = v is E.A;
        }
        if (v == E.B)
        {
            Console.WriteLine("M20 second");
        }
        
    }
    static void Main()
    {
        foreach (var x in new E[] { E.Z, E.A, E.B }) M0(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M1(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M2(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M3(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M4(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M5(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M6(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M7(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M8(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M9(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M10(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M11(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M12(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M13(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M14(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M15(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M16(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M17(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M18(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M19(x);
        foreach (var x in new E[] { E.Z, E.A, E.B }) M20(x);
    }
}
