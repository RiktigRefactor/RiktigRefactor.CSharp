// ATTACK a Y
// ATTACK b X
using System;
record B(int /*@a*/X) { public int X = X * 2; } record C(int /*@b*/Q) { protected int X { get; } = 5; public int G() => X + Q; }
class P { static void Main() { Console.WriteLine(new B(1).X); Console.WriteLine(new C(2).G()); } }
