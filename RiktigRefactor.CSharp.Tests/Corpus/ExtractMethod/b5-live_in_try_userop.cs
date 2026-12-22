// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
struct U { public int v; public static U operator +(U a, U b) { if (b.v == 0) throw new Exception("op"); return a; } public static implicit operator U(int i) { if (i == 7) throw new Exception("conv"); return new U { v = i }; } }
class P { static void Main() { int a = 0; U u = default; try { /*[sel*/a = 5; u = 7;/*]sel*/ } catch (Exception e) { Console.WriteLine(a + e.Message); } } }
