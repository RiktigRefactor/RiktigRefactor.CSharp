// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
struct Z { static Z() { Console.WriteLine("cctor"); } public int v; public void M() { Func<int, int> f = x => /*[sel*/x * 2/*]sel*/; Console.WriteLine(f(3)); } }
class P { static void Main() { Console.WriteLine("start"); default(Z).M(); } }
