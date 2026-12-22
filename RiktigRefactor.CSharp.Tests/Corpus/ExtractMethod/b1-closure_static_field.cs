// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static Action act = () => { };
    static void Helper() { act(); }
    static void Main() { int a = 0; act = () => a++; /*[sel*/Helper(); int b = a;/*]sel*/ Console.WriteLine(b); }
}
