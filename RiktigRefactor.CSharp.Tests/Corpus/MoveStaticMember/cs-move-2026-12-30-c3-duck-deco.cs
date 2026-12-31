// ATTACK a Q --widen-accessibility
using System;
class P { void Deconstruct(out int a, out int b) { a = b = 1; } public static int /*@a*/F(P p) { p.Deconstruct(out var a, out _); return a; } }
static class X { public static void Deconstruct(this P p, out int a, out int b) { a = b = 9; } }
class Q { }
class M { static void Main() { var (a, b) = new P(); Console.WriteLine(a); Console.WriteLine(new P() is (9, 9)); Console.WriteLine(P.F(new P())); } }
