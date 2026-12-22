// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { string s = "12"; bool c = s.Length > 5; /*[sel*/if (c && int.TryParse(s, out var n)) Console.WriteLine("y");/*]sel*/ n = 5; Console.WriteLine(n); } }
