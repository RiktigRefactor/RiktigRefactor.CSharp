// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
struct Z { public int v; public void M() { static int L(int x) { return /*[sel*/x * 2/*]sel*/; } Console.WriteLine(L(3)); } }
class P { static void Main() { default(Z).M(); } }
