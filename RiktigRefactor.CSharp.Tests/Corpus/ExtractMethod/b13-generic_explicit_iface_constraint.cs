// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
interface I { string M<T>(T x) where T : class, new(); }
class D : I { string I.M<T>(T x) { /*[sel*/T y = new T(); string s = (x == y) + (y as object == null ? "n" : "o") + typeof(T).Name;/*]sel*/ return s; } }
class P { static void Main() { Console.WriteLine(((I)new D()).M(new object())); } }
