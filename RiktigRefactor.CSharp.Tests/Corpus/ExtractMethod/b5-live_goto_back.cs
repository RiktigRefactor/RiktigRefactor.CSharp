// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { int n = 0; top: Console.WriteLine(n); if (n < 3) { /*[sel*/n++;/*]sel*/ goto top; } } }
