// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static int s = 10;
    static void Bump() { s++; }
    static void M(in int x) { /*[sel*/Bump(); Console.WriteLine(x);/*]sel*/ }
    static void Main() { M(in s); Console.WriteLine(s); }
}
