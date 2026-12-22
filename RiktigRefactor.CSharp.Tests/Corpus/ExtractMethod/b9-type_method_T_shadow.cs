// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class G<T> { public void M<T>(T item, G<T> g) { var copy = item; /*[sel*/string s = copy!.ToString() + typeof(T).Name; var c2 = copy;/*]sel*/ Console.WriteLine(s + c2); } }
class P { static void Main() { new G<int>().M("x", new G<string>()); } }
