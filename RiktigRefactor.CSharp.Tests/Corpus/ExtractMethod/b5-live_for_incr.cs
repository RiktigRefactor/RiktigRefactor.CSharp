// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { for (int i = 0; i < 6; i++) { /*[sel*/i++;/*]sel*/ Console.WriteLine(i); } } }
