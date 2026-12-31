// ATTACK a Spot
using System;
class P { static void Main() { var p = new Point(1); Console.WriteLine(string.Concat(p, p)); } }
record /*@a*/Point(int X);
