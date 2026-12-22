// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class Outer { public class List<T> { public int Count => 99; }
  class P2 { public static void M() { var l = new System.Collections.Generic.List<int> { 1 }; var m = new List<int>(); /*[sel*/int n = l.Count + m.Count; var l2 = l; var m2 = m;/*]sel*/ Console.WriteLine(n + l2.Count + m2.Count); } }
  static void Main() { P2.M(); } }
