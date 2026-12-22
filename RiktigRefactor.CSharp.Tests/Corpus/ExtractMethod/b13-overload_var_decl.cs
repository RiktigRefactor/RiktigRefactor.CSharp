// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P { static string Pick(long x) => "long"; static string Pick(int x) => "int"; static string Pick(object x) => "obj"; static string Pick(int? x) => "int?"; static string Pick<T>(T x) => "T:" + typeof(T).Name;
  static void Main() { bool c = true; /*[sel*/var a = c ? 1 : 2L; var b = c ? 1 : (int?)null; var d = (1, "s"); var e = new[] { 1, 2.0 }; var f = c ? (object)1 : "s"; var g = 'a' + 1; var h = 1u + 1; var i = (short)1 + (short)2; var j = c ? default : 5m;/*]sel*/
     Console.WriteLine(Pick(a) + Pick(b) + Pick(d) + Pick(e) + Pick(f) + Pick(g) + Pick(h) + Pick(i) + Pick(j)); } }
