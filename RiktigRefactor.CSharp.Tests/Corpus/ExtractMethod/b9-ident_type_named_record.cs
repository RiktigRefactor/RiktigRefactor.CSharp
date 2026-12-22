// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class @record { public int v = 3; } class @async { public int v = 4; } class @await { public int v = 5; } class @field { public int v = 5; } class @required { public int v = 1; } class @file { public int v = 1; } class @partial { public int v = 1; }
class P { static void Main() { var a = new @record(); var b = new @async(); var c = new @await(); var d = new @field(); var e = new @required(); var f = new @file(); var g = new @partial(); /*[sel*/int n = a.v + b.v + c.v + d.v + e.v + f.v + g.v; var c2 = c; var b2 = b; var f2 = f; var g2 = g; var e2 = e;/*]sel*/ Console.WriteLine(n + c2.v + b2.v + f2.v + g2.v + e2.v); } }
