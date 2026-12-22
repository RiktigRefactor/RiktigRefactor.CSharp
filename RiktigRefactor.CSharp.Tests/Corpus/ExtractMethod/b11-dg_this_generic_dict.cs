// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { int k = 3; Func<int> M<T>() { /*[sel*/Func<int> f = () => k;/*]sel*/ return f; }
  static void Main() { var p = new P(); var set = new HashSet<Func<int>> { p.M<int>(), p.M<string>(), p.M<object>(), p.M<int>() }; Console.WriteLine(set.Count); } }
