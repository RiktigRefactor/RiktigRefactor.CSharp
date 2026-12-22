// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class Z { static Z() { Console.WriteLine("cctor"); } public static int M(int x) { return /*[sel*/x * 2/*]sel*/; } }
class P { static void Main() { Console.WriteLine("start"); Console.WriteLine(Z.M(2)); } }
