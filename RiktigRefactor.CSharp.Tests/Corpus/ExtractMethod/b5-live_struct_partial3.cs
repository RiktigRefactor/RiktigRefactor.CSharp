// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { S s; s.v = 1; /*[sel*/s.v += 5;/*]sel*/ s.w = 2; Console.WriteLine(s.v + s.w); } }
