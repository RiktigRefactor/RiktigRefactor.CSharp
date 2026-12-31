// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { Console.WriteLine(new D()); } }
record Box<T>(T Value);
record D() : Box<Point>(new Point(1));
record /*@a*/Point(int /*@b*/X);
