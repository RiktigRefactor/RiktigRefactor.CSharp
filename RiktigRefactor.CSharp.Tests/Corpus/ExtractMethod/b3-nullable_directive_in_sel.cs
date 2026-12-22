// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { int a = 1;
        /*[sel*/a++;
#nullable disable
        string s = null;/*]sel*/
        string t = null;
#nullable restore
        Console.WriteLine(a + (s ?? "n") + (t ?? "n"));
} }
