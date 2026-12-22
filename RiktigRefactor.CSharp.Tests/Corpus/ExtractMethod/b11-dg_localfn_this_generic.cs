// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { int k = 2; Func<int> M<T>() { /*[sel*/int L() => k; Func<int> f = L;/*]sel*/ return f; }
  static void Main() { var p = new P(); Console.WriteLine(p.M<int>() == p.M<string>()); Console.WriteLine(p.M<int>() == p.M<int>()); } }
