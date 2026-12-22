// ATTACK 1 Outer.T
// ATTACK 1_2 Part
// ATTACK 2 T3
// ATTACK 3 T3
using System;
using System.Runtime.CompilerServices;
static unsafe class S {
    [MethodImpl(MethodImplOptions.NoInlining)] public static int /*@1_2*//*@1*/ReadIt() { Span<int> s = stackalloc int[64]; int sum = 0; foreach (var v in s) sum |= v; return sum; }
    [MethodImpl(MethodImplOptions.NoInlining)] public static void Dirty() { Span<long> s = stackalloc long[64]; s.Fill(-1); Use(s); }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Use(Span<long> s) { }
    public static int /*@2*/Lam() { Func<int> f = [SkipLocalsInit] () => 1; return f(); }
    public static int* /*@3*/Ptr(int* p) => p + 1;
}
[SkipLocalsInit] static class Outer { public static class T { } }
static partial class Part { }
static class T3 { }
static class Program { static void Main() { S.Dirty(); Console.WriteLine(S.ReadIt()); Console.WriteLine(S.Lam()); unsafe { Console.WriteLine(S.Ptr(null) != null); } } }
//// FILE Part2.cs
using System.Runtime.CompilerServices;
[SkipLocalsInit] static partial class Part { }
