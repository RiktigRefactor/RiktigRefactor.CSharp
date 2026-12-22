// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static int s = 10;
    static void Show() { Console.WriteLine(s); }
    static void M(out int x) { /*[sel*/x = 1; Show();/*]sel*/ }
    static void Main() { M(out s); Console.WriteLine(s); }
}
