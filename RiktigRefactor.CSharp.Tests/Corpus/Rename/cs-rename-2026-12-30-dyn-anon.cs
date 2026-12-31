// ATTACK a Total
// ATTACK b t2
using System;
class P { static void Main() { int /*@a*/count = 1; string /*@b*/t = "x"; dynamic d = new { count, t, t.Length }; Console.WriteLine(d.count + d.t + d.Length); } }
