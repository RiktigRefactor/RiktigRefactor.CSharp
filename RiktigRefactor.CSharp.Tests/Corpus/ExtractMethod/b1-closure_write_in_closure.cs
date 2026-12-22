// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Main() { int a = 1;
        /*[sel*/Action g = () => a = 42; g();/*]sel*/
        Console.WriteLine(a); }
}
