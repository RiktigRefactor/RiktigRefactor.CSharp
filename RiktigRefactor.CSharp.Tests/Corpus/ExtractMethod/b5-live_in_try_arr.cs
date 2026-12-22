// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { int a = 0; int[] r = new int[1]; try { /*[sel*/a = 5; r[a] = 1;/*]sel*/ } catch (IndexOutOfRangeException) { Console.WriteLine(a); } } }
