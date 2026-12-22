// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static int s = 10;
    static void M(ref int x) { /*[sel*/x = 1; Console.WriteLine(s);/*]sel*/ Console.WriteLine(x); }
    static void Main() { M(ref s); Console.WriteLine(s); }
}
