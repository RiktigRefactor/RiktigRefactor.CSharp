// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { Point? p = new Point(1); Console.WriteLine($"{p ?? (object)"none"}"); } }
record /*@a*/Point(int /*@b*/X);
