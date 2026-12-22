// ATTACK 1 T
// ATTACK 2 S
// ATTACK 3 T
using System;
using System.Runtime.CompilerServices;
static unsafe class S {
    [MethodImpl(MethodImplOptions.NoInlining)] public static int /*@1*/ReadIt() { Span<int> s = stackalloc int[64]; int sum = 0; foreach (var v in s) sum |= v; return sum; }
    [MethodImpl(MethodImplOptions.NoInlining)] public static int /*@3*/ReadLocal() { int* p = stackalloc int[64]; return p[10]; }
    [MethodImpl(MethodImplOptions.NoInlining)] public static void Dirty() { Span<long> s = stackalloc long[64]; s.Fill(-1); Use(s); }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Use(Span<long> s) { }
}
[SkipLocalsInit] static unsafe class T {
    [MethodImpl(MethodImplOptions.NoInlining)] public static int /*@2*/ReadT() { Span<int> s = stackalloc int[64]; int sum = 0; foreach (var v in s) sum |= v; return sum; }
}
static class Program { static void Main() { S.Dirty(); Console.WriteLine(S.ReadIt()); S.Dirty(); Console.WriteLine(S.ReadLocal()); S.Dirty(); Console.WriteLine(T.ReadT() != 0 ? "garbage" : "zero"); } }
