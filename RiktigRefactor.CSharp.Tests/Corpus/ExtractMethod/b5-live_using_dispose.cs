// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
class D : IDisposable { public Func<int>? peek; public void Dispose() { } }
class P { static void Main() { int a = 0, z = 0; using (var d = new D()) { try { /*[sel*/a = 5; a /= z;/*]sel*/ } catch (DivideByZeroException) when (a == 5) { Console.WriteLine("f5"); } catch (DivideByZeroException) { Console.WriteLine("other"); } } } }
