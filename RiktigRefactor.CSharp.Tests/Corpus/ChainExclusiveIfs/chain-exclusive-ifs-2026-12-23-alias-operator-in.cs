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
// ATTACK m25 -
// ATTACK m26 -
// ATTACK m27 -
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
struct S
{
    public static int operator +(in int a, S b) { Unsafe.AsRef(in a) = 2; return 0; }
    public static int operator +(S b, in int a) { Unsafe.AsRef(in a) = 2; return 0; }
    public static bool operator ==(in int a, S b) { Unsafe.AsRef(in a) = 2; return false; }
    public static bool operator !=(in int a, S b) => false;
    public static implicit operator S(in int a) { Unsafe.AsRef(in a) = 2; return default; }
    public static S operator -(S a) => a;
    public static S operator &(S a, S b) => a;
    public static bool operator true(S a) => false;
    public static bool operator false(S a) => false;
    public override bool Equals(object? o) => false; public override int GetHashCode() => 0;
}
struct T { public static explicit operator T(in int a) { Unsafe.AsRef(in a) = 2; return default; } public static T operator +(T a, T b) => a; }
struct U { public static implicit operator U(in int? a) { Unsafe.AsRef(in a) = 2; return default; } }
class K { public static implicit operator K(in int a) { Unsafe.AsRef(in a) = 2; return new K(); } public void M() { } }
static class X2
{
    extension(int)
    {
        public static int operator *(in int a, K b) { Unsafe.AsRef(in a) = 2; return 0; }
    }
}
class P
{
    static void TakeS(S s) { }
    static System.Collections.Generic.IEnumerable<S> Y(int v) { yield return v; }
    static S RetS(int v) => v;
    class Holder { public S F; public Holder() { } public Holder(S s) { } }
    static void M0(int v)
    {
        
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            _ = new S() + v;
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
            _ = v == new S();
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
            TakeS(v);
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
            var a = new S[] { v };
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
            S s; s = v;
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
            S[] a = [v];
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
            (S, int) t = (v, 0);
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
            _ = true ? v : new S();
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
            _ = (T)v;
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
            _ = (T)v + (T)3;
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
            K k = v;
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
            ((K)v).M();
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
            _ = v * new K();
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
            foreach (S s in Y(v)) { }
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
            object o = (S)v;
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
            var l = new System.Collections.Generic.List<S> { v };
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
            _ = (v, 1) == (new S(), 1);
        }
        if (v == 2)
        {
            Console.WriteLine("M16 second");
        }
        
    }
    static void M17(int v)
    {
        
        /*@m17*/if (v == 1)
        {
            Console.WriteLine("M17 first");
            S s = default; s += v;
        }
        if (v == 2)
        {
            Console.WriteLine("M17 second");
        }
        
    }
    static void M18(int v)
    {
        
        /*@m18*/if (v == 1)
        {
            Console.WriteLine("M18 first");
            _ = new S() switch { _ => (S)v };
        }
        if (v == 2)
        {
            Console.WriteLine("M18 second");
        }
        
    }
    static void M19(int v)
    {
        
        /*@m19*/if (v == 1)
        {
            Console.WriteLine("M19 first");
            Func<S> f = () => v; f();
        }
        if (v == 2)
        {
            Console.WriteLine("M19 second");
        }
        
    }
    static void M20(int v)
    {
        
        /*@m20*/if (v == 1)
        {
            Console.WriteLine("M20 first");
            _ = RetS(v);
        }
        if (v == 2)
        {
            Console.WriteLine("M20 second");
        }
        
    }
    static void M21(int v)
    {
        
        /*@m21*/if (v == 1)
        {
            Console.WriteLine("M21 first");
            S? s = v;
        }
        if (v == 2)
        {
            Console.WriteLine("M21 second");
        }
        
    }
    static void M22(int v)
    {
        
        /*@m22*/if (v == 1)
        {
            Console.WriteLine("M22 first");
            var s = new S(); s = s & v;
        }
        if (v == 2)
        {
            Console.WriteLine("M22 second");
        }
        
    }
    static void M23(int v)
    {
        
        /*@m23*/if (v == 1)
        {
            Console.WriteLine("M23 first");
            var d = new System.Collections.Generic.Dictionary<int, S> { [0] = v };
        }
        if (v == 2)
        {
            Console.WriteLine("M23 second");
        }
        
    }
    static void M24(int v)
    {
        
        /*@m24*/if (v == 1)
        {
            Console.WriteLine("M24 first");
            _ = new Holder { F = v };
        }
        if (v == 2)
        {
            Console.WriteLine("M24 second");
        }
        
    }
    static void M25(int v)
    {
        
        /*@m25*/if (v == 1)
        {
            Console.WriteLine("M25 first");
            _ = new Holder(v);
        }
        if (v == 2)
        {
            Console.WriteLine("M25 second");
        }
        
    }
    static void M26(int v)
    {
        
        /*@m26*/if (v == 1)
        {
            Console.WriteLine("M26 first");
            S s = v == 1 ? v : v;
        }
        if (v == 2)
        {
            Console.WriteLine("M26 second");
        }
        
    }
    static void M27(int v)
    {
        S s = v;
        /*@m27*/if (v == 1)
        {
            Console.WriteLine("M27 first");
            
        }
        if (v == 2)
        {
            Console.WriteLine("M27 second");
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
        foreach (var x in new int[] { 0, 1, 2 }) M25(x);
        foreach (var x in new int[] { 0, 1, 2 }) M26(x);
        foreach (var x in new int[] { 0, 1, 2 }) M27(x);
    }
}
