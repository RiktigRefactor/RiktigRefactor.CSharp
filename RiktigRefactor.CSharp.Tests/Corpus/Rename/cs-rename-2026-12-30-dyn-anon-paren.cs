// ATTACK a y
// ATTACK b z
using System;
class P { static void Main() { var /*@a*/x = "q"; int /*@b*/@int = 3; var d = new { x, @int, W = x! }; Console.WriteLine(d); } }
