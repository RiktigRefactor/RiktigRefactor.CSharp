// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { /*[sel*/const int K = 3; int a = K + 1;/*]sel*/ switch (a) { case K: Console.WriteLine("k"); break; default: Console.WriteLine(a + K); break; } } }
