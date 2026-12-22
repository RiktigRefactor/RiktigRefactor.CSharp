// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Main() { var acts = new List<Func<int>>();
        for (int i = 0; i < 3; i++) { /*[sel*/acts.Add(() => i);/*]sel*/ }
        foreach (var f in acts) Console.WriteLine(f()); }
}
