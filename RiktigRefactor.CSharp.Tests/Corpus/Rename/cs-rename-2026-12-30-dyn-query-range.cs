// ATTACK a y
// ATTACK b w
using System;
using System.Linq;
class P { static void Main() { var q = from /*@a*/x in new[] { 1, 2 } let /*@b*/z = x * 2 select new { x, z }; foreach (var a in q) Console.WriteLine(a); } }
