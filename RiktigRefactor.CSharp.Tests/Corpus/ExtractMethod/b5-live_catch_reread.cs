// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { int a = 0; for (int i = 0; i < 3; i++) { try { if (i == 1) throw new Exception(); } catch { Console.WriteLine(a); } /*[sel*/a += 10;/*]sel*/ } } }
