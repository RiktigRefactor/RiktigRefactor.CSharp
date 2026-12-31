// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { var v = new Point(1); Console.WriteLine(new { v }.ToString()); } }
record struct /*@a*/Point(int /*@b*/X);
