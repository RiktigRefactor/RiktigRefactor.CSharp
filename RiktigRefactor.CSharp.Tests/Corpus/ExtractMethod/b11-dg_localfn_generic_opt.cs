// ATTACK sel Extracted --allow-delegate-identity-changes
using System;
using System.Collections.Generic;
using System.Linq;
class P { static Func<int> M<T>() { /*[sel*/static int L() => 1; Func<int> f = L;/*]sel*/ return f; }
  static void Main() { Console.WriteLine(M<int>() == M<string>()); Console.WriteLine(M<int>() == M<int>()); } }
