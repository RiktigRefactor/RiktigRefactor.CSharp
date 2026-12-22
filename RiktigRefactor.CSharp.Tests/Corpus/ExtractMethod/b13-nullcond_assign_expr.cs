// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class N { public int v; }
class P { static int F(string s) { Console.Write(s); return s.Length; } static void Main() { N? a = new N(), b = null; b?.v = /*[sel*/F("yy") + 1/*]sel*/; a?.v = /*[*/ /*]*/F("x"); Console.WriteLine(a.v); } }
