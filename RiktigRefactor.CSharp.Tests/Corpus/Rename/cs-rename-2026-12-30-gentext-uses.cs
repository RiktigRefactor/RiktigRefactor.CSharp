// ATTACK a Spot
// ATTACK b Horiz
using System;
using System.Linq;
var p = new Point(1, 2);
string s = ""; s += p; Console.WriteLine(s);
record Point(int X, int Y);
//// FILE A.cs
record /*@a*/Point2(int /*@b*/X);
static class Z { public static string F(Point2 p) => new System.Text.StringBuilder().Append(p).ToString(); }
