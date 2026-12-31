// ATTACK a Spot
using System;
class P { static void Main() { object o = new Point(1); Console.WriteLine(o is Point p ? p.ToString().Length : 0); } }
record /*@a*/Point(int X);
