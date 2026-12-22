// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static void Main() { var d = new Dictionary<string, List<int>>.KeyCollection(new Dictionary<string, List<int>> { ["a"] = new() }); var e = new Dictionary<int, int> { [1] = 2 }.GetEnumerator(); e.MoveNext(); /*[sel*/int n = d.Count + e.Current.Value; var d2 = d; var e2 = e;/*]sel*/ Console.WriteLine(n + d2.Count + e2.Current.Key); } }
