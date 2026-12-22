// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static int s = 10;
    static int Bump() { return ++s; }
    static void M(in int x) { int r = /*[sel*/Bump() + x/*]sel*/; Console.WriteLine(r); }
    static void Main() { M(in s); Console.WriteLine(s); }
}
