// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static Func<int> M<T>() { /*[sel*/Func<int> f = () => 1;/*]sel*/ return f; }
  static void Main() { Console.WriteLine(M<int>() == M<string>()); Console.WriteLine(M<int>() == M<int>()); } }
