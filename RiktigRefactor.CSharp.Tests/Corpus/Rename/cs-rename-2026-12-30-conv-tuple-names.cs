// ATTACK a b
// ATTACK b Item2
// ATTACK c Rest
using System;
class P { static void Main() { int /*@a*/a = 1; int /*@b*/c = 3; int /*@c*/d = 4; var t = (a, c, d); Console.WriteLine(t.a + t.c + t.d); var u = (a, b: 2); Console.WriteLine(u); } }
