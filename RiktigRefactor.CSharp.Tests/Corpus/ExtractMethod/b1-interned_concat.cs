// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Main() { string s = /*[sel*/"a"/*]sel*/ + "b"; Console.WriteLine(ReferenceEquals(s, "ab")); }
}
