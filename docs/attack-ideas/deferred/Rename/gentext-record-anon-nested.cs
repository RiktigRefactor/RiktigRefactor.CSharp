// ATTACK a Spot
using System;
class P { static void Main() { var a = new { B = new { C = new Point(1) } }; Console.WriteLine($"{a}"); } }
record /*@a*/Point(int X);
