// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
interface IQ { int Q(); }
struct Z : IQ { S f; readonly int IQ.Q() { /*[sel*/f.Inc();/*]sel*/ return f.v; } }
class P { static void Main() { Console.WriteLine(((IQ)new Z()).Q()); } }
