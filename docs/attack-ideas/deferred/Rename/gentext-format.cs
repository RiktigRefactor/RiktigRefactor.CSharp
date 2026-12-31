// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { var p = new Point(1); FormattableString f = $"{p}"; Console.WriteLine(f.ToString()); } }
record /*@a*/Point(int /*@b*/X);
