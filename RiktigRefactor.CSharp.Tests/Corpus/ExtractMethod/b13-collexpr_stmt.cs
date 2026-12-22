// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P { static void Main() { int a = 1, b = 2; /*[sel*/List<int> l = [a, b, .. new[] { 3 }]; IEnumerable<int> e = [b]; int[] arr = [.. l, a]; ReadOnlySpan<int> ro = [a, a]; int n = ro.Length;/*]sel*/ Console.WriteLine(l.Count + e.GetType().Name.Length * 0 + arr.Length + n); } }
