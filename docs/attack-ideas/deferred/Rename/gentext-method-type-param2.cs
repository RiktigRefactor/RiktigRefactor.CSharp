// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { F(new Point(1)); } static void F<T>(T t) where T : Point => Console.WriteLine($"{t}"); }
record /*@a*/Point(int /*@b*/X);
