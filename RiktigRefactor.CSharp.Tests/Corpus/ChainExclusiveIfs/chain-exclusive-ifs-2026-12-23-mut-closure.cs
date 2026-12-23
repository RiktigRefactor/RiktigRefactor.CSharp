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
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
class P
{
    static void Set(out int x) { x = 2; }
    static void Bump(ref int x) { x++; }
    static void M0(int v)
    {
        Action a = () => v = 2;
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            a();
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void M1(int v)
    {
        void L() { v = 2; }
        /*@m1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
            L();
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
            void L() { v = 2; } L();
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
        
    }
    static void M3(int v)
    {
        Action a = delegate { v = 2; };
        /*@m3*/if (v == 1)
        {
            Console.WriteLine("M3 first");
            a();
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
        
    }
    static void M4(int v)
    {
        Func<int> a = () => v++;
        /*@m4*/if (v == 1)
        {
            Console.WriteLine("M4 first");
            a();
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
        
    }
    static void M5(int v)
    {
        void L() { Set(out v); }
        /*@m5*/if (v == 1)
        {
            Console.WriteLine("M5 first");
            L();
        }
        if (v == 2)
        {
            Console.WriteLine("M5 second");
        }
        
    }
    static void M6(int v)
    {
        Action a = () => { void In() => v = 2; In(); };
        /*@m6*/if (v == 1)
        {
            Console.WriteLine("M6 first");
            a();
        }
        if (v == 2)
        {
            Console.WriteLine("M6 second");
        }
        
    }
    static void M7(int v)
    {
        Action a = () => Bump(ref v);
        /*@m7*/if (v == 1)
        {
            Console.WriteLine("M7 first");
            a();
        }
        if (v == 2)
        {
            Console.WriteLine("M7 second");
        }
        
    }
    static void M8(int v)
    {
        void L() { (v, _) = (2, 2); }
        /*@m8*/if (v == 1)
        {
            Console.WriteLine("M8 first");
            L();
        }
        if (v == 2)
        {
            Console.WriteLine("M8 second");
        }
        
    }
    static void M9(int v)
    {
        var q = System.Linq.Enumerable.Select(new[] { 2 }, x => v = x);
        /*@m9*/if (v == 1)
        {
            Console.WriteLine("M9 first");
            foreach (var z in q) { }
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
            L();
        }
        if (v == 2)
        {
            Console.WriteLine("M10 second");
        }
        void L() { v = 2; }
    }
    static void M11(int v)
    {
        Action a = () => { };
        /*@m11*/if (v == 1)
        {
            Console.WriteLine("M11 first");
            a();
        }
        if (v == 2)
        {
            Console.WriteLine("M11 second");
        }
        a = () => v = 2;
    }
    static void M12(int v)
    {
        Func<int> rd = () => v;
        /*@m12*/if (v == 1)
        {
            Console.WriteLine("M12 first");
            Console.WriteLine(rd());
        }
        if (v == 2)
        {
            Console.WriteLine("M12 second");
        }
        
    }
    static void M13(int v)
    {
        int L() => v;
        /*@m13*/if (v == 1)
        {
            Console.WriteLine("M13 first");
            Console.WriteLine(L());
        }
        if (v == 2)
        {
            Console.WriteLine("M13 second");
        }
        
    }
    static void M14(int v)
    {
        Action? a = null;
        /*@m14*/if (v == 1)
        {
            Console.WriteLine("M14 first");
            a?.Invoke();
        }
        if (v == 2)
        {
            Console.WriteLine("M14 second");
        }
        a = () => v++;
    }
    static void M15(int v)
    {
        var q = from x in new[] { 2 } select v = x;
        /*@m15*/if (v == 1)
        {
            Console.WriteLine("M15 first");
            foreach (var z in q) { }
        }
        if (v == 2)
        {
            Console.WriteLine("M15 second");
        }
        
    }
    static void M16(int v)
    {
        Action a = () => { v ^= 3; };
        /*@m16*/if (v == 1)
        {
            Console.WriteLine("M16 first");
            a();
        }
        if (v == 2)
        {
            Console.WriteLine("M16 second");
        }
        
    }
    static void M17(int v)
    {
        Action a = static () => { };
        /*@m17*/if (v == 1)
        {
            Console.WriteLine("M17 first");
            a();
        }
        if (v == 2)
        {
            Console.WriteLine("M17 second");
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
    }
}
