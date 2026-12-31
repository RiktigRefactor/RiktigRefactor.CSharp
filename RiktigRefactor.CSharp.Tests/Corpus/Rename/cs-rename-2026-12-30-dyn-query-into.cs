// ATTACK a y
using System;
using System.Linq;
class P { static void Main() { var q = from x in new[] { 1, 2 } group x by x % 2 into /*@a*/g select new { g.Key, g = g.Count() }; foreach (var a in q) Console.WriteLine(a); } }
