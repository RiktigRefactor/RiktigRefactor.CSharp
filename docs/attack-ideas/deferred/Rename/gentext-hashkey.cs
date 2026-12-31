// ATTACK a Spot
using System;
using System.Collections.Generic;
using System.Linq;
class P { static void Main() { var d = new Dictionary<string,int> { [new Point(1).ToString()] = 1 }; Console.WriteLine(d.ContainsKey("Point { X = 1 }")); } }
record /*@a*/Point(int X);
