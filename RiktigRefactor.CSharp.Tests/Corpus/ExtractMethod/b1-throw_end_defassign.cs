// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Main() { int y; bool c = Environment.TickCount > -1 || true;
        if (c) { y = 1; } else { /*[sel*/throw new Exception("x");/*]sel*/ }
        Console.WriteLine(y); }
}
