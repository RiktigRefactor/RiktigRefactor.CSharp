// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { var xs = new[] { 1, 5, 20 };
    /*[sel*/int c = 1; var q = xs.Where(x => x > c);/*]sel*/
    c = 10; Console.WriteLine(q.Count()); } }
