// ATTACK a Spot
// ATTACK b Horiz
using System;
using System.Collections.Generic;
using System.Linq;
class P { static void Main() { Console.WriteLine(string.Join(";", new[] { new Point(1) }.Select(p => p.ToString()))); } }
record /*@a*/Point(int /*@b*/X);
