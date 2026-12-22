// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { object o = 5; if (/*[sel*/o is int k/*]sel*/ && k > 2) Console.WriteLine(k); } }
