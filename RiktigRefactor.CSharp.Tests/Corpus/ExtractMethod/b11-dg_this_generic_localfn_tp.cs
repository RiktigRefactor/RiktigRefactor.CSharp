// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { int k = 1; (Func<int>, Func<int>) M() { Func<int> L<U>() { /*[sel*/Func<int> f = () => k;/*]sel*/ return f; } return (L<int>(), L<string>()); }
  static void Main() { var (a, b) = new P().M(); Console.WriteLine(a == b); } }
