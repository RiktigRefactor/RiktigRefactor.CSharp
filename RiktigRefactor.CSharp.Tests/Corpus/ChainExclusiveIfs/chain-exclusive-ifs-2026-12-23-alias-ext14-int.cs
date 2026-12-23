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
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
enum E { Z, A, B }
static class X
{
    extension(ref int x)
    {
        public void Bump() { x = 2; }
        public int P { get { x = 2; return 0; } set { x = 2; } }
    }
    extension(ref E x)
    {
        public void Bump() { x = E.B; }
        public int P { get { x = E.B; return 0; } set { x = E.B; } }
    }
    extension(in int x)
    {
        public void BumpIn() { Unsafe.AsRef(in x) = 2; }
        public int PIn { get { Unsafe.AsRef(in x) = 2; return 0; } }
    }
    extension(ref int? x)
    {
        public void BumpN() { x = 2; }
    }
    public static void Deconstruct(this in int x, out int a, out int b) { Unsafe.AsRef(in x) = 2; a = b = 0; }
    public static void Old(this ref E x) { x = E.B; }
    public static System.Runtime.CompilerServices.TaskAwaiter GetAwaiter(this in int x) { Unsafe.AsRef(in x) = 2; return System.Threading.Tasks.Task.CompletedTask.GetAwaiter(); }
    public static System.Collections.Generic.IEnumerator<int> GetEnumerator(this in int x) { Unsafe.AsRef(in x) = 2; return System.Linq.Enumerable.Empty<int>().GetEnumerator(); }
}
class P
{
    static void M0(int v)
    {
        
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            v.Bump();
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void M1(int v)
    {
        
        /*@m1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
            _ = v.P;
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static void M2(int v)
    {
        
        /*@m2*/if (v == 1)
        {
            Console.WriteLine("M2 first");
            v.P = 5;
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
        
    }
    static void M3(int v)
    {
        
        /*@m3*/if (v == 1)
        {
            Console.WriteLine("M3 first");
            v.P++;
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
        
    }
    static void M4(int v)
    {
        
        /*@m4*/if (v == 1)
        {
            Console.WriteLine("M4 first");
            v.P += 1;
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
        
    }
    static void M5(int v)
    {
        
        /*@m5*/if (v == 1)
        {
            Console.WriteLine("M5 first");
            v.BumpIn();
        }
        if (v == 2)
        {
            Console.WriteLine("M5 second");
        }
        
    }
    static void M6(int v)
    {
        
        /*@m6*/if (v == 1)
        {
            Console.WriteLine("M6 first");
            _ = v.PIn;
        }
        if (v == 2)
        {
            Console.WriteLine("M6 second");
        }
        
    }
    static void M7(int v)
    {
        
        /*@m7*/if (v == 1)
        {
            Console.WriteLine("M7 first");
            var (a, b) = v;
        }
        if (v == 2)
        {
            Console.WriteLine("M7 second");
        }
        
    }
    static void M8(int v)
    {
        
        /*@m8*/if (v == 1)
        {
            Console.WriteLine("M8 first");
            _ = v is (0, 0);
        }
        if (v == 2)
        {
            Console.WriteLine("M8 second");
        }
        
    }
    static void M9(int v)
    {
        
        /*@m9*/if (v == 1)
        {
            Console.WriteLine("M9 first");
            _ = v is { P: 0 };
        }
        if (v == 2)
        {
            Console.WriteLine("M9 second");
        }
        
    }
    static void M10(int v)
    {
        
        /*@m10*/if (v == 1)
        {
            Console.WriteLine("M10 first");
            _ = v is { PIn: 0 };
        }
        if (v == 2)
        {
            Console.WriteLine("M10 second");
        }
        
    }
    static void M11(int v)
    {
        
        /*@m11*/if (v == 1)
        {
            Console.WriteLine("M11 first");
            _ = v switch { (0, 0) => 1, _ => 2 };
        }
        if (v == 2)
        {
            Console.WriteLine("M11 second");
        }
        
    }
    static void M12(int v)
    {
        
        /*@m12*/if (v == 1)
        {
            Console.WriteLine("M12 first");
            foreach (var q in v) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M12 second");
        }
        
    }
    static void M13(int v)
    {
        
        /*@m13*/if (v == 1)
        {
            Console.WriteLine("M13 first");
            X.Bump(ref v);
        }
        if (v == 2)
        {
            Console.WriteLine("M13 second");
        }
        
    }
    static void M14(int v)
    {
        
        /*@m14*/if (v == 1)
        {
            Console.WriteLine("M14 first");
            (int a, int b) = v;
        }
        if (v == 2)
        {
            Console.WriteLine("M14 second");
        }
        
    }
    static void M15(int v)
    {
        
        /*@m15*/if (v == 1)
        {
            Console.WriteLine("M15 first");
            _ = new { v.P };
        }
        if (v == 2)
        {
            Console.WriteLine("M15 second");
        }
        
    }
    static void M16(int v)
    {
        
        /*@m16*/if (v == 1)
        {
            Console.WriteLine("M16 first");
            int a, b; (a, b) = v;
        }
        if (v == 2)
        {
            Console.WriteLine("M16 second");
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
    }
}
