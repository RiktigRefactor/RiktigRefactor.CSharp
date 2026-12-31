// ATTACK a Horiz
// ATTACK b Spot
using System;
class P { static void Main() { Console.WriteLine(new Q(1)); } }
record /*@b*/Point(int /*@a*/X);
record Q(int Z) : Point(Z) { public override string ToString() => base.ToString(); }
