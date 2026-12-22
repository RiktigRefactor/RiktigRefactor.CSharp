// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static (Func<int>, Func<int>) M() { Func<int> L<U>() { /*[sel*/Func<int> f = () => 1;/*]sel*/ return f; } return (L<int>(), L<string>()); }
  static void Main() { var (a, b) = M(); Console.WriteLine(a == b); } }
