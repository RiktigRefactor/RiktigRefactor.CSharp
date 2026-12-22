// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class G<T> { T f = default!; public void M<U>(U item) { var a = f; /*[sel*/string s = (a?.ToString() ?? "null") + typeof(U).Name + item; var a2 = a;/*]sel*/ Console.WriteLine(s + a2); } }
class P { static void Main() { new G<int>().M("x"); } }
