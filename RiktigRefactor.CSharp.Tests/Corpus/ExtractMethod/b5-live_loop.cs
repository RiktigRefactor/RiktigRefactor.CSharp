// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { int acc = 0; for (int i = 0; i < 4; i++) { Console.WriteLine(acc); /*[sel*/acc += i; int t = acc * 2;/*]sel*/ if (t > 100) break; } } }
