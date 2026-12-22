// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { var t = (1, "a"); /*[sel*/var (p, q) = t; (int r, var u) = t;/*]sel*/ Console.WriteLine(p + q + r + u); } }
