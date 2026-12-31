// ATTACK a Horiz
using System;
class P { static void Main() { Console.WriteLine(new Q(1, 2)); } }
abstract record Point(int /*@a*/X);
record Q(int X, int Y) : Point(X);
