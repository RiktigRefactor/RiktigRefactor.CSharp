// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { /*[sel*/var f = (int x, ref int y) => x + y; var g = (int x = 3) => x;/*]sel*/ int q = 2; Console.WriteLine(f(1, ref q) + g()); } }
