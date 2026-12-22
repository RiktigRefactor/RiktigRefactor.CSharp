// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { int n = 0; S s = default; do { /*[sel*/s.Inc(); n = s.v;/*]sel*/ } while (s.v < 3); Console.WriteLine("done"); } }
