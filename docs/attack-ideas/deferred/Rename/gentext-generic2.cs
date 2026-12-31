// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { Console.WriteLine($"{new Outer(new Box<Point>(new Point(1)))}"); } }
record Outer(Box<Point> B);
record Box<T>(T Value);
record /*@a*/Point(int /*@b*/X);
