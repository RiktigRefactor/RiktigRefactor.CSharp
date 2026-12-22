// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Main() { int a = 0; Func<int> inc = () => ++a; int r = /*[sel*/inc() * 10 + a/*]sel*/; Console.WriteLine(r); }
}
