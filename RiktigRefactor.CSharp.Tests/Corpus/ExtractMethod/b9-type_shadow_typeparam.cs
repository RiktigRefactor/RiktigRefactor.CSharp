// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class G<List, String> { public void M() { var l = new System.Collections.Generic.List<int> { 1 }; string s = "abc"; System.String s2 = "de"; /*[sel*/int n = l.Count + s.Length + s2.Length; var l2 = l; var s3 = s2;/*]sel*/ Console.WriteLine(n + l2.Count + s3.Length); } }
class P { static void Main() { new G<int, int>().M(); } }
