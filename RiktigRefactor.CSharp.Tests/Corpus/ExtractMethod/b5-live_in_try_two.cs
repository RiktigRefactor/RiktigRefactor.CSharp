// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { int a = 0, b = 0; string? s = null; try { /*[sel*/a = 5; b = s!.Length;/*]sel*/ } catch (NullReferenceException) { Console.WriteLine(a + " " + b); } } }
