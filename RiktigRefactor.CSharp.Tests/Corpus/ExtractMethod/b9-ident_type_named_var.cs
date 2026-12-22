// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class var { public int v = 3; public static var operator +(var a, int b) { a.v += b; return a; } }
class P { static void Main() { var x = new var(); /*[sel*/var y = x + 1; int n = y.v;/*]sel*/ Console.WriteLine(n + y.v); } }
