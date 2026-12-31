// ATTACK a Total
using System;
class P { static void Main() { var d = new { /*@a*/Count = 1 }; object e = new { Count = 1 }; Console.WriteLine(d.Equals(e) + " " + d.Count); } }
