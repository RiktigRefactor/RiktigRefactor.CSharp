// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
struct Z { S f; public readonly int Q { get { /*[sel*/f.Inc();/*]sel*/ return f.v; } } public int R { readonly get { /*[*/ /*]*/ return 0; } set { } } }
class P { static void Main() { Console.WriteLine(new Z().Q); } }
