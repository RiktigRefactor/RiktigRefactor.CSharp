// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class G<A> { int k = 3; public Func<int> M<T>() { /*[sel*/Func<int> f = () => k;/*]sel*/ return f; } }
class P { static void Main() { var p = new G<int>(); Console.WriteLine(p.M<int>() == p.M<string>()); } }
