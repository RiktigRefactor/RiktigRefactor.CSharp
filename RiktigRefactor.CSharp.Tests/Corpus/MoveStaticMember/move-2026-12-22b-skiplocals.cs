// ATTACK a Q
// ATTACK b P
using System;
using System.Runtime.CompilerServices;
[SkipLocalsInit]
unsafe class P
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int /*@a*/Sum() { byte* p = stackalloc byte[256]; int s = 0; for (int i = 0; i < 256; i++) s += p[i]; return s; }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void Dirty() { byte* p = stackalloc byte[512]; for (int i = 0; i < 512; i++) p[i] = 1; Use(p); }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Use(byte* p) { }
}
unsafe class Q
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static int /*@b*/Sum2() { byte* p = stackalloc byte[256]; int s = 0; for (int i = 0; i < 256; i++) s += p[i]; return s; }
}
class Prog { static void Main() { P.Dirty(); int a = P.Sum(); P.Dirty(); int b = Q.Sum2(); Console.WriteLine((a != 0) + " " + (b != 0)); } }
