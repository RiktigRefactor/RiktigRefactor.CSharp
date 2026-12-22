// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { string s = "12"; bool ok = /*[sel*/int.TryParse(s, out var n)/*]sel*/; Console.WriteLine(n); } }
