// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class P { static void Run(Action f) { try { f(); } catch { } } static void Main() { int[] box = new int[1]; int a = 0; Run(() => { int z = 0; /*[sel*/z = 5; box[0] = z; z = z / (z - 5);/*]sel*/ }); Console.WriteLine(box[0]); } }
