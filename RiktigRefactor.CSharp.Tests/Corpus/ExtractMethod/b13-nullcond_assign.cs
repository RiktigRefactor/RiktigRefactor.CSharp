// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class N { public int v; public N? next; public int[]? arr; }
class P { static int F(string s) { Console.Write(s); return s.Length; } static void Main() { N? a = new N(), b = null;
   /*[sel*/a?.v = F("x"); b?.v = F("y"); a?.next?.v = F("z"); a?.arr?[0] = F("w"); b?.v += 1;/*]sel*/ Console.WriteLine(a.v); } }
