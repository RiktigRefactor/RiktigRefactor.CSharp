// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
struct Z { public int v; public IEnumerable<int> M() { /*[sel*/v += 5; int a = v * 2;/*]sel*/ yield return v + a; v++; yield return v; } }
class P { static void Main() { var z = new Z { v = 1 }; Console.WriteLine(string.Join(",", z.M()) + " " + z.v); } }
