// ATTACK a Spot
// ATTACK b Horiz
using System;
class P { static void Main() { var w = new System.IO.StringWriter(); w.Write(new Point(1)); w.WriteLine("{0}", new Point(2)); Console.Write(w); } }
record /*@a*/Point(int /*@b*/X);
