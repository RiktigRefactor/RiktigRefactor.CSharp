// ATTACK a X
using System;
class C { public int X; public int Y; } class P { static int /*@a*/Z = 4; static void Main() { var c = new C { X = Z, Y = Z }; Console.WriteLine(c.X); var d = c is { X: 4 }; Console.WriteLine(d); } }
