// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Main() { int a = 0; object o = "s"; try { /*[sel*/a = 5; a += (int)o;/*]sel*/ } catch (InvalidCastException) { Console.WriteLine(a); } } }
