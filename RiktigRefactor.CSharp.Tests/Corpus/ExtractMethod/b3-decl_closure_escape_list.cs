// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { var list = new List<Action>();
    /*[sel*/int c = 1; list.Add(() => c++);/*]sel*/
    list[0](); Console.WriteLine(c); } }
