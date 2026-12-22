// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { int a = 0; try { Console.WriteLine("t"); } finally { /*[sel*/a = 5; Console.WriteLine(a);/*]sel*/ } Console.WriteLine(a); } }
