// ATTACK a total
// ATTACK b Item2
// ATTACK c Rest
using System;
class P { static void Main() { int /*@a*/sum = 1, /*@b*/other = 2; int /*@c*/more = 5; var t = (sum, other); var u = (more, sum); (int total, int other) v = t; Console.WriteLine(v.total + u.Item1 + t.Item1); Console.WriteLine(t); } }
