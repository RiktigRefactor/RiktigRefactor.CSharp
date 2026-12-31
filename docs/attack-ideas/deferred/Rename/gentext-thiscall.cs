// ATTACK a Horiz
// ATTACK b Spot
using System;
class P { static void Main() { new Point(1).Show(); } }
record /*@b*/Point(int /*@a*/X) { public void Show() => Console.WriteLine(ToString()); }
