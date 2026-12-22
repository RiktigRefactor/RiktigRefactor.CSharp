// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { /*[sel*/var t = (x: 1, y: "s"); var arr = new[] { (k: 1, v: 2) };/*]sel*/ Console.WriteLine(t.x + t.y + arr[0].v); } }
