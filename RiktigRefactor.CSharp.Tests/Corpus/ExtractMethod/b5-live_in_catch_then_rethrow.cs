// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void M() { int a = 0; try { try { throw new Exception("x"); } catch { /*[sel*/a = 5;/*]sel*/ throw; } } finally { Console.WriteLine(a); } } static void Main() { try { M(); } catch { Console.WriteLine("c"); } } }
