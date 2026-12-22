// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { int z = L(5); /*[sel*/int L(int x) => x + 1; int a = L(1);/*]sel*/ Console.WriteLine(a + z); } }
