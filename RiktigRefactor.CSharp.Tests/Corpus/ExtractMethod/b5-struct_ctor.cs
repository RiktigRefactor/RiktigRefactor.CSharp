// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
struct Z { public int v; public Z(int a) { v = 0; int b = /*[sel*/a * 2/*]sel*/; v = b; } }
class P { static void Main() { Console.WriteLine(new Z(2).v); } }
