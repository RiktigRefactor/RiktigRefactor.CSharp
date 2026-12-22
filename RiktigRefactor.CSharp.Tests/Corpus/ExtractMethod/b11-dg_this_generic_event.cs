// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { int k = 3; event Func<int>? Ev; void Sub<T>() { /*[sel*/Ev += () => k;/*]sel*/ } void Unsub<T>() { Ev -= () => k; } 
  static void Main() { var p = new P(); p.Sub<int>(); Console.WriteLine(p.Ev?.GetInvocationList().Length ?? 0); } }
