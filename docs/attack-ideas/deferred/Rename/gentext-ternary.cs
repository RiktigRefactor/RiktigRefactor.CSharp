// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { var p = new Point(1); Console.WriteLine(p.X > 0 ? p : "none" as object); } }
record /*@a*/Point(int /*@b*/X);
