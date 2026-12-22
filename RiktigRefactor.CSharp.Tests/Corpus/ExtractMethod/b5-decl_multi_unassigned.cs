// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { /*[sel*/int a, b = 2;/*]sel*/ a = b + 1; Console.WriteLine(a + b); } }
