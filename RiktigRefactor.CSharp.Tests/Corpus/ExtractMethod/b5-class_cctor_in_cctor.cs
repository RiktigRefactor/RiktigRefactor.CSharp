// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class Z { public static int V; static Z() { int x = 3; /*[sel*/V = x * 2;/*]sel*/ Console.WriteLine("cctor" + V); } }
class P { static void Main() { Console.WriteLine("start"); Console.WriteLine(Z.V); } }
