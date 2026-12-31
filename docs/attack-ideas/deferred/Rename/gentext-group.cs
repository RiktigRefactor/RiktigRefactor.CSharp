// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { Func<string?> f = new Point(1).ToString; Console.WriteLine(f()); } }
record /*@a*/Point(int /*@b*/X);
