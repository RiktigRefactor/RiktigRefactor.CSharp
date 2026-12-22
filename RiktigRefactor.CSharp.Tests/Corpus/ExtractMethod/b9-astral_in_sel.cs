// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static void Main() { int a = 1; /*[sel*/string s = "😀" + a; int n = s.Length;/*]sel*/ Console.WriteLine(n); } }
