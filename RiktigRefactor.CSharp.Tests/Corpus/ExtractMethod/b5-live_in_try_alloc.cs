// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { int a = 0; int n = -1; int[] q; try { /*[sel*/a = 5; q = new int[n];/*]sel*/ } catch (OverflowException) { Console.WriteLine(a); } } }
