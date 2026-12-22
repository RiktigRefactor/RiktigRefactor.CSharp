// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { var xs = new[] { 1, 5, 20 };
    /*[sel*/int c = 1; var q = from x in xs where x > c select x;/*]sel*/
    c = 10; Console.WriteLine(q.Count()); } }
