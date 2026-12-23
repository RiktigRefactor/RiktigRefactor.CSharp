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
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Diagnostics.CodeAnalysis;
class CI
{
    public CI() { }
    public CI(in int x) { Unsafe.AsRef(in x) = 2; }
    public int this[in int x] { get { Unsafe.AsRef(in x) = 2; return 0; } set { Unsafe.AsRef(in x) = 2; } }
    public int this[in int x, string s] { get => 0; set { Unsafe.AsRef(in value) = 2; } }
    public void operator +=(in int a) { Unsafe.AsRef(in a) = 2; }
    public static CI operator -(CI c, in int a) { Unsafe.AsRef(in a) = 2; return c; }
    public static CI operator <<(CI c, in int a) { Unsafe.AsRef(in a) = 2; return c; }
    public event DIn? Ev;
    public void Raise(int q) { }
    public void RaiseEv(ref int v) { }
    public static void Gen<T>(in T x) where T : struct { Unsafe.As<T, int>(ref Unsafe.AsRef(in x)) = 2; }
    public void Named(int a = 0, in int x = 0) { Unsafe.AsRef(in x) = 2; }
    public virtual void Virt(in int x) { Unsafe.AsRef(in x) = 2; }
}
delegate void DIn(in int x);
interface II { static abstract void SA(in int x); void Inst(in int x); }
struct Impl : II { public static void SA(in int x) { Unsafe.AsRef(in x) = 2; } public void Inst(in int x) { Unsafe.AsRef(in x) = 2; } }
class P
{
    static void Call<T>(int v) where T : II { T.SA(v); }
    static DIn d2 = (in int x) => Unsafe.AsRef(in x) = 2;
    static void M0(int v)
    {
        var c = new CI();
        /*@m0*/if (v == 1)
        {
            Console.WriteLine("M0 first");
            c[v] = 1;
        }
        if (v == 2)
        {
            Console.WriteLine("M0 second");
        }
        
    }
    static void M1(int v)
    {
        var c = new CI();
        /*@m1*/if (v == 1)
        {
            Console.WriteLine("M1 first");
            c[v]++;
        }
        if (v == 2)
        {
            Console.WriteLine("M1 second");
        }
        
    }
    static void M2(int v)
    {
        CI? c = new CI();
        /*@m2*/if (v == 1)
        {
            Console.WriteLine("M2 first");
            _ = c?[v];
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
            _ = new CI { [v] = 1 };
        }
        if (v == 2)
        {
            Console.WriteLine("M3 second");
        }
        
    }
    static void M4(int v)
    {
        var c = new CI();
        /*@m4*/if (v == 1)
        {
            Console.WriteLine("M4 first");
            c += v;
        }
        if (v == 2)
        {
            Console.WriteLine("M4 second");
        }
        
    }
    static void M5(int v)
    {
        var c = new CI();
        /*@m5*/if (v == 1)
        {
            Console.WriteLine("M5 first");
            c -= v;
        }
        if (v == 2)
        {
            Console.WriteLine("M5 second");
        }
        
    }
    static void M6(int v)
    {
        var c = new CI();
        /*@m6*/if (v == 1)
        {
            Console.WriteLine("M6 first");
            c <<= v;
        }
        if (v == 2)
        {
            Console.WriteLine("M6 second");
        }
        
    }
    static void M7(int v)
    {
        var c = new CI();
        /*@m7*/if (v == 1)
        {
            Console.WriteLine("M7 first");
            _ = c << v;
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
            CI c = new(v);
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
            CI.Gen(v);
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
            new CI().Named(x: v);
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
            new CI().Virt(v);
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
            Call<Impl>(v);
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
            ((II)new Impl()).Inst(v);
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
            DIn d = (in int x) => Unsafe.AsRef(in x) = 2; d(v);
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
            L(v); static void L(in int x) { Unsafe.AsRef(in x) = 2; }
        }
        if (v == 2)
        {
            Console.WriteLine("M15 second");
        }
        
    }
    static void M16(int v)
    {
        var c = new CI();
        /*@m16*/if (v == 1)
        {
            Console.WriteLine("M16 first");
            c[0, "a"] = v;
        }
        if (v == 2)
        {
            Console.WriteLine("M16 second");
        }
        
    }
    static void M17(int v)
    {
        dynamic c = new CI();
        /*@m17*/if (v == 1)
        {
            Console.WriteLine("M17 first");
            c.Virt(v);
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
            _ = new CI()[x: v];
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
            var c = new CI(); (c[v], c[0]) = (1, 2);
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
            d2.Invoke(v);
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
            d2?.Invoke(v);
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
            _ = new CI() - v;
        }
        if (v == 2)
        {
            Console.WriteLine("M22 second");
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
    }
}
