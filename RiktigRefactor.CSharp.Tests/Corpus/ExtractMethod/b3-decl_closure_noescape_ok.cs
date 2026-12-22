// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() {
    /*[sel*/int c = 1; Func<int> f = () => c; int d = f();/*]sel*/
    c = 5; Console.WriteLine(c + d); } }
