// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P { static string M<T, U>(T xs, U seed) where T : IEnumerable<U> where U : IComparable<U> { /*[sel*/int n = 0; foreach (var x in xs) if (x.CompareTo(seed) > 0) n++;/*]sel*/ return n + typeof(T).Name; } static void Main() { Console.WriteLine(M(new List<int> { 1, 5, 9 }, 4)); } }
