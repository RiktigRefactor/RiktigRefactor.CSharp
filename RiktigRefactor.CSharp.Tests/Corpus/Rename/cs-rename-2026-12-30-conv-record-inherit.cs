// ATTACK a Y
// ATTACK b Y
using System;
record B { public int /*@a*/X { get; init; } = 7; } record D(int X) : B; record E(int /*@b*/Z) : B; class P { static void Main() { Console.WriteLine(new D(1).X); Console.WriteLine(new E(2).Z + new E(2).X); } }
