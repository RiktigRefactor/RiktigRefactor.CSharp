// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { Console.WriteLine(new D(new Point(1))); } }
record Box<T>(T Value);
record D(Point P) : Box<Point>(P);
record /*@a*/Point(int /*@b*/X);
