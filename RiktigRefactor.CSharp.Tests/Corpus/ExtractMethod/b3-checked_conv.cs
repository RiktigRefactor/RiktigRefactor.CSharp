// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { long a = long.MaxValue;
    try { checked { foreach (var q in new[] { 1 }) { Func<int> f = delegate { return /*[sel*/(int)a/*]sel*/; }; Console.WriteLine(f()); } } } catch (OverflowException) { Console.WriteLine("ovf"); } } }
