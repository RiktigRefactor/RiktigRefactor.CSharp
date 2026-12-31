// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { var p = new Point(1); Console.WriteLine(string.Join(",", p, 1)); } }
record /*@a*/Point(int /*@b*/X);
