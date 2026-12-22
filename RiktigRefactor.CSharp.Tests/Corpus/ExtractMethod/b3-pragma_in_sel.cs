// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { [Obsolete] static int Old() => 1;
    static void Main() { int a = 1;
        /*[sel*/a++;
#pragma warning disable CS0612
        a += Old();/*]sel*/
        a += Old();
#pragma warning restore CS0612
        Console.WriteLine(a);
} }
