// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { int a = int.MaxValue - 1; try { /*[sel*/a++; a++;/*]sel*/ } catch { } Console.WriteLine(a); } }
