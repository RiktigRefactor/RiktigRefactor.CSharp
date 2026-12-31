// ATTACK a Spot
// ATTACK b Horiz
// ATTACK c Vert
using System;
class P { static void Main() { Console.WriteLine(new Point { X = 1, Y = 2 }); } }
record /*@a*/Point { public int /*@b*/X; public int /*@c*/Y { get; set; } }
