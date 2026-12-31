// ATTACK a Y
// ATTACK b Y
using System;
partial record B(int X) { } partial record B { public int /*@a*/X { get; } = X * 2; } partial record C(int /*@b*/X); partial record C { public int X { get; } = X * 3; }
class P { static void Main() { var (a, _) = (new B(1), 0); a.Deconstruct(out var z); Console.WriteLine(z); Console.WriteLine(new C(2).X); } }
