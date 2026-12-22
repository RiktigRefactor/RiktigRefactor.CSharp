// ATTACK sel nameof
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Main() { string s = "v"; string t = /*[sel*/s + "!"/*]sel*/; Console.WriteLine(t); Q.Show(); }
    class Q { public static void Show() { string s = "zz"; Console.WriteLine(nameof(s)); } }
}
