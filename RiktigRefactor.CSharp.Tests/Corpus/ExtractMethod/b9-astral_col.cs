// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static void Main() { int a = 1; string s = "😀😀"; int b = /*[sel*/a + 41/*]sel*/; Console.WriteLine(s.Length + b); } }
