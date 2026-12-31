// ATTACK a Total
using System;
class P { static void Main() { var d = new { /*@a*/Count = 1 }; dynamic e = d; Console.WriteLine(e.Count + d.Count); } }
