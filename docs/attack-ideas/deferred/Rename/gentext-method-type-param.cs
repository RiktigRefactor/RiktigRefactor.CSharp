// ATTACK a Spot
using System;
class P { static void Main() { F(new Point(1)); } static void F<T>(T t) where T : Point => Console.WriteLine(t.ToString()); }
record /*@a*/Point(int X);
