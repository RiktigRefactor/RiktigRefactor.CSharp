// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { int k = 3; Func<int> Wrap(Func<int> f) => f; Func<int> M<T>() { return /*[sel*/Wrap(() => k)/*]sel*/; }
  static void Main() { var p = new P(); Console.WriteLine(p.M<int>() == p.M<string>()); Console.WriteLine(p.M<int>() == p.M<int>()); } }
