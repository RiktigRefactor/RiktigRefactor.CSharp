// ATTACK a Deconstruct
// ATTACK b Deconstruct
using System;
record R(int A, int B) { public void /*@a*/D(out int x, out int y) { x = 8; y = 9; } } static class X { public static void /*@b*/E(this C c, out int a, out int b) { a = 1; b = 2; } } class C { public void Deconstruct(out int a, out int b, out int c) { a = b = c = 0; } }
class P { static void Main() { var (a, b) = new R(1, 2); Console.WriteLine(a + b); if (new C() is (var c, _, _)) Console.WriteLine(c); } }
