// ATTACK a y
// ATTACK b x
using System;
class P { static int I(int i) { Console.Write(i); return i; } static void F(int /*@a*/x, int z) => Console.WriteLine(x - z); static void G(int q, object x, int r = 1) => Console.WriteLine("g1"); static void G(object q, int /*@b*/y) => Console.WriteLine("g2"); static void Main() { F(z: I(1), x: I(2)); G(1, x: 2); G(1, y: 2); } }
