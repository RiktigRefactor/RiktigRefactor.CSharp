// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P { static int M<T>(T x, Func<T, int> f) where T : allows ref struct { /*[sel*/int n = f(x) + 1;/*]sel*/ return n; } static void Main() { Console.WriteLine(M(new ReadOnlySpan<int>(new[] { 1, 2 }), s => s.Length)); } }
