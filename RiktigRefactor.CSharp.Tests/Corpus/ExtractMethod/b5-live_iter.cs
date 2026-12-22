// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static IEnumerable<int> It() { int a = 0; for (int i = 0; i < 3; i++) { /*[sel*/a += i; a *= 2;/*]sel*/ yield return a; } } static void Main() { foreach (var x in It()) Console.WriteLine(x); } }
