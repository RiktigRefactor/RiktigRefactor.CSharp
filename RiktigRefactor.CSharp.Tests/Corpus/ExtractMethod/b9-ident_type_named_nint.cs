// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class nint { public int v = 3; }
class P { static void Main() { var x = new nint(); /*[sel*/var y = x; int n = y.v;/*]sel*/ Console.WriteLine(n + y.v); } }
