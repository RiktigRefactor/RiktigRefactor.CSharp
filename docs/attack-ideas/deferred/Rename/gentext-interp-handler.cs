// ATTACK a Spot
// ATTACK b Horiz
using System;
using System.Runtime.CompilerServices;
class P { static void Main() { Log($"{new Point(1)}"); } static void Log(H h) => Console.WriteLine(h.S); }
[InterpolatedStringHandler] class H { public string S = ""; public H(int a, int b) { } public void AppendFormatted<T>(T t) => S += t; public void AppendFormatted(Point t, int k = 0) => S += t; }
record /*@a*/Point(int /*@b*/X);
