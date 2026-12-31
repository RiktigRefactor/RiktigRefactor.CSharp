// ATTACK a Count
using System;
class P { static void Main() { var d = new { /*@a*/Total = 1 }; object e = new { Count = 1 }; Console.WriteLine(d.Equals(e) + " " + d.Total); } }
