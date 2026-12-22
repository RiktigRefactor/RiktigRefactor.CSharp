// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { var t = (1, "a"); int p = 0; /*[sel*/(p, var q) = t;/*]sel*/ Console.WriteLine(p + q); } }
