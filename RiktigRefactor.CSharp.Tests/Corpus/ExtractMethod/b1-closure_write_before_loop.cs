// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Main() { int a = 0; var fs = new List<Func<int>>();
        for (int i = 0; i < 3; i++) { a += 10; /*[sel*/fs.Add(() => a);/*]sel*/ }
        foreach (var f in fs) Console.WriteLine(f()); }
}
