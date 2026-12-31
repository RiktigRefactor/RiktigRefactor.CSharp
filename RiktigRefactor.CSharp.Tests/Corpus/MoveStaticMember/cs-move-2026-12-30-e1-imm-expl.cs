// ATTACK a S
using System; using System.Runtime.InteropServices; using System.Runtime.CompilerServices;
class P { public static System.Collections.Immutable.ImmutableArray<S> /*@a*/X; static void Main() { try { R(); } catch (Exception e) { Console.WriteLine(e.GetType()); } }
  static void R() { Console.WriteLine(new S().ToString()); T(); } static void T() { X = default!; object? y = X; Console.WriteLine(y is null ? "null" : y.GetType().Name); } }
[StructLayout(LayoutKind.Explicit)] struct S { [FieldOffset(0)] public int V; }
struct W<T> { public T V; } class CW<T> { public T V = default!; } struct S2 { public S A; } [InlineArray(3)] struct IA<T> { T e; } interface I<T> { } unsafe struct Ptr<T> { public void* P; }
