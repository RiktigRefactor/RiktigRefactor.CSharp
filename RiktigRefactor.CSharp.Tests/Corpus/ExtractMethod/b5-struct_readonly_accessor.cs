// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
struct Z { S f; public int R { readonly get { /*[sel*/f.Inc();/*]sel*/ return f.v; } set { f.v = value; } } }
class P { static void Main() { Console.WriteLine(new Z().R); } }
