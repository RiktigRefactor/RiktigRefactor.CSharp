// ATTACK a Total
using System;
using System.Collections.Generic;
using System.Linq;
class C { public int /*@a*/Count => 3; }
class P { static void Main() { List<dynamic> l = new() { new C() }; foreach (var x in l) Console.WriteLine(x.Count); Console.WriteLine(l.Sum(x => (int)x.Count)); } }
