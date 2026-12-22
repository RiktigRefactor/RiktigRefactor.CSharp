// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
readonly record struct Z(int A) { S F { get; } = default; public int M() { /*[sel*/F.Inc();/*]sel*/ return F.v + A; } }
class P { static void Main() { Console.WriteLine(new Z(1).M()); } }
