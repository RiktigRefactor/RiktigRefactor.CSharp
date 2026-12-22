// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P { static ref int Find(int[] a, int k) => ref a[k]; static void Main() { var arr = new[] { 1, 2, 3 }; int k = 1;
   /*[sel*/ref int r = ref Find(arr, k); r += 10; ref readonly int q = ref arr[0]; k = q + r; Span<int> sp = arr; sp[2] = k;/*]sel*/ Console.WriteLine(string.Join(",", arr) + k); } }
