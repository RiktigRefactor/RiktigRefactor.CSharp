// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { /*[sel*/dynamic d = 5; var e = d + 1;/*]sel*/ Console.WriteLine(e.GetType().Name + d.ToString()); } }
