// ATTACK sel Extracted --allow-delegate-identity-changes
using System;
using System.Collections.Generic;
using System.Linq;
class P { static Func<int> M<T>(int seed) { /*[sel*/int y = seed * 2; Func<int> f = () => y;/*]sel*/ return f; }
  static void Main() { var a = M<int>(1); var b = M<string>(1); Console.WriteLine(a.Method == b.Method); Console.WriteLine(a.Method.IsGenericMethod + " " + a.Target!.GetType().IsGenericType); } }
