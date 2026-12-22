// ATTACK a Split
// ATTACK b Deconstruct
using System.Runtime.CompilerServices;
class C : ITuple { public void /*@a*/Deconstruct(out int a, out int b) { a = 1; b = 2; } public int Length => 2; public object? this[int i] => 10 * (i + 1); }
class C2 { public void /*@b*/Unpack(out int a, out int b) { a = 1; b = 2; } }
static class X { public static void Deconstruct(this C c, out int a, out int b) { a = 5; b = 6; } public static void Deconstruct(this C2 c, out int a, out int b) { a = 7; b = 8; } }
class P { static void Main() { var (a, b) = new C(); object o = new C(); System.Console.WriteLine(a + " " + b + " " + (o is (10, 20)) + (new C() is (1, 2))); var (c, d) = new C2(); System.Console.WriteLine(c + d); new C2().Unpack(out c, out d); } }
