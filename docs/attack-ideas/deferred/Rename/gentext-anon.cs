// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { var q = new { V = new Point(1) }; Console.WriteLine(q); } }
record /*@a*/Point(int /*@b*/X);
