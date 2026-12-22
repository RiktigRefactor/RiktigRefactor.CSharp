// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
struct Z { public int v; public void M() { /*[sel*/this = new Z { v = 9 };/*]sel*/ Console.WriteLine(v); } }
class P { static void Main() { new Z().M(); } }
