// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { int n = 1; int k = 0; switch (n) { case 1: /*[sel*/k = 5;/*]sel*/ goto case 2; case 2: Console.WriteLine(k); break; } } }
