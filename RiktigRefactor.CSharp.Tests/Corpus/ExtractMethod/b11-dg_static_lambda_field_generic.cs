// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static int s = 1; static Func<int> M<T>() { /*[sel*/Func<int> f = static () => s;/*]sel*/ return f; }
  static void Main() { Console.WriteLine(M<int>() == M<string>()); } }
