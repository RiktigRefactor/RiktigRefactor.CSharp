// ATTACK a Horiz
using System;
class P { static void Main() { Console.WriteLine(new Point(1).Str()); } }
static class X { public static string Str(this Point p) => p + ""; }
record Point(int /*@a*/X);
