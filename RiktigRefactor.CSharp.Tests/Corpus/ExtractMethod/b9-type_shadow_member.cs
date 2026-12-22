// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { int Task = 7; int List = 8; string String = "m"; int Console2 = 1;
  void M() { var t = System.Threading.Tasks.Task.FromResult(3); var l = new System.Collections.Generic.List<int> { 1 }; /*[sel*/int n = t.Result + l.Count + Task + List;/*]sel*/ Console.WriteLine(n); }
  static void Main() { new P().M(); } }
