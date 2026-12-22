// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
struct Z { public int v; public async Task<int> M() { /*[sel*/v += 5; int a = v * 2;/*]sel*/ await Task.Yield(); return v + a; } }
class P { static void Main() { var z = new Z { v = 1 }; Console.WriteLine(z.M().Result + " " + z.v); } }
