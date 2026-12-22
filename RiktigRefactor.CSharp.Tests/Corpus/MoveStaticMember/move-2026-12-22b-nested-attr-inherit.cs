// ATTACK a Q
// ATTACK b Outer.Q2
// ATTACK c Q
// ATTACK d Q
// ATTACK e Outer2.Inner
using System;
using System.Runtime.CompilerServices;
[SkipLocalsInit]
unsafe class Outer
{
    public class P
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int /*@a*/Sum() { Span<byte> p = stackalloc byte[256]; int s = 0; for (int i = 0; i < 256; i++) s += p[i]; return s; }
    }
    public class Q2 { }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void Dirty() { byte* p = stackalloc byte[512]; for (int i = 0; i < 512; i++) p[i] = 1; Use(p); }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Use(byte* p) { }
}
class P0
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int /*@b*/Sum() { Span<byte> p = stackalloc byte[256]; int s = 0; for (int i = 0; i < 256; i++) s += p[i]; return s; }
    [MethodImpl(MethodImplOptions.NoInlining), SkipLocalsInit]
    public static int /*@c*/Sum3() { Span<byte> p = stackalloc byte[256]; int s = 0; for (int i = 0; i < 256; i++) s += p[i]; return s; }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int /*@e*/Sum5() { Span<byte> p = stackalloc byte[256]; int s = 0; for (int i = 0; i < 256; i++) s += p[i]; return s; }
}
partial class PP
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int /*@d*/Sum4() { Span<byte> p = stackalloc byte[256]; int s = 0; for (int i = 0; i < 256; i++) s += p[i]; return s; }
}
[SkipLocalsInit] partial class PP { }
class Q { }
partial class Outer2 { public class Inner { } }
[SkipLocalsInit] partial class Outer2 { }
class Prog
{
    static void Main()
    {
        Outer.Dirty(); int a = Outer.P.Sum(); Outer.Dirty(); int b = P0.Sum(); Outer.Dirty(); int c = P0.Sum3(); Outer.Dirty(); int d = PP.Sum4(); Outer.Dirty(); int e = P0.Sum5();
        Console.WriteLine((a != 0) + " " + (b != 0) + " " + (c != 0) + " " + (d != 0) + " " + (e != 0));
    }
}
