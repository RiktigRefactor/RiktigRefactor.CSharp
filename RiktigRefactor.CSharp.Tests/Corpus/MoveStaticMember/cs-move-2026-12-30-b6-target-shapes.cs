// ATTACK a T1
// ATTACK b T2
// ATTACK c T3
// ATTACK d T4
// ATTACK e T5
// ATTACK f T6
// ATTACK g T7
// ATTACK h T8
// ATTACK i T9
// ATTACK j T10
// ATTACK k T11
using System;
class P { public static int /*@a*/A() => 1; public static int /*@b*/B() => 1; public static int /*@c*/C() => 1; public static int /*@d*/D() => 1; public static int /*@e*/E() => 1; public static int /*@f*/F() => 1; public static int /*@g*/G() => 1; public static int /*@h*/H() => 1; public static int /*@i*/I() => 1; public static int /*@j*/J() => 1; public static int /*@k*/K() => 1;
  static void Main() { Console.WriteLine(A() + B() + C() + D() + E() + F() + G() + H() + I() + J() + K()); Console.WriteLine(new T2(3) + " " + new T9 { X = 1, Y = 2 }.X); } }
class T1;
record T2(int X);
struct T3 { public int X; };
class T4 { /* only comment */ } // after
class T5 { // comment
}
record struct T6(int A);
partial class T7 { } partial class T7 { public int X = 1; }
readonly ref struct T8 { public readonly Span<int> X; }
[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit)] struct T9 { [System.Runtime.InteropServices.FieldOffset(0)] public int X; [System.Runtime.InteropServices.FieldOffset(0)] public int Y; }
[System.Runtime.CompilerServices.InlineArray(4)] struct T10 { int e; }
abstract class T11 { public abstract void M();
  /* trailing */ }
