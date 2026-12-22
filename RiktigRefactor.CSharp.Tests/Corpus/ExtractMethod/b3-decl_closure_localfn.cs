// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { var list = new List<Func<int>>();
    /*[sel*/int c = 1; int L() => c; list.Add(L);/*]sel*/
    c = 10; Console.WriteLine(list[0]()); } }
