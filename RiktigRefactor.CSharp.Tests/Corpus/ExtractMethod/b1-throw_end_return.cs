// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static int M(bool c) { if (c) return 1; /*[sel*/throw new Exception("x");/*]sel*/ }
    static void Main() { Console.WriteLine(M(true)); }
}
