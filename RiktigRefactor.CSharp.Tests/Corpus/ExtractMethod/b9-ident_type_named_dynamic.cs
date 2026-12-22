// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class @dynamic { public int v = 3; }
class P { static void Main() { @dynamic x = new @dynamic(); /*[sel*/var y = x; int n = y.v;/*]sel*/ Console.WriteLine(n + y.v); } }
