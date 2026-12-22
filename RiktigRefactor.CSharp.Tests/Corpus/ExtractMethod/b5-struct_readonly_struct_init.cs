// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
struct S { public int v; public int w; public void Inc() { v++; } }
readonly struct Z { readonly S f; public int X { get => f.v; init { /*[sel*/f.Inc();/*]sel*/ } } }
class P { static void Main() { Console.WriteLine(new Z { X = 1 }.X); } }
