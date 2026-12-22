// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static int M(int[] a) { int s = 0; foreach (var q in/*[sel*/(a.Reverse().ToArray())/*]sel*/) s = s * 10 + q; return s; } static void Main() { Console.WriteLine(M(new[] { 1, 2 })); } }
