// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { /*[sel*/var an = new { A = 1 };/*]sel*/ Console.WriteLine(an.A); } }
