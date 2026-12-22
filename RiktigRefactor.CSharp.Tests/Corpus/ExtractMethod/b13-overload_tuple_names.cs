// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P { static string Pick((int a, int b) t) => "ab" + t.a; static string Pick<T>(T x) => "T";
  static void Main() { int a = 1, b = 2; /*[sel*/var t = (a, b); (long, long) w = t; var u = (x: a, y: b);/*]sel*/ Console.WriteLine(Pick(t) + Pick(u) + Pick(w) + (t == u)); } }
