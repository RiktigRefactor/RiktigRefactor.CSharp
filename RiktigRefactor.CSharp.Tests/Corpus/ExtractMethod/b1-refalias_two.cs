// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void M(ref int x, ref int y) { /*[sel*/x++; y++;/*]sel*/ Console.WriteLine(x + " " + y); }
    static void Main() { int v = 0; M(ref v, ref v); Console.WriteLine(v); }
}
