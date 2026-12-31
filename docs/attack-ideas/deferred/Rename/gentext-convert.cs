// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { var p = new Point(1); Console.WriteLine(Convert.ToString(p)); } }
record /*@a*/Point(int /*@b*/X);
