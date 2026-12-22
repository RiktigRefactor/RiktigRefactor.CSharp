// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { S s; /*[sel*/s.v = 4; s.w = 5;/*]sel*/ Console.WriteLine(s.v + s.w); } }
