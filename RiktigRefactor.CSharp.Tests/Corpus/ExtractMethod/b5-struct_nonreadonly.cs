// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
struct Z { S f; public int M() { /*[sel*/f.Inc();/*]sel*/ return f.v; } }
class P { static void Main() { Console.WriteLine(new Z().M()); } }
