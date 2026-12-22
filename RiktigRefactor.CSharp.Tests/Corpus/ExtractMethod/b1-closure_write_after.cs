// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Main() { int a = 1; Func<int> f;
        /*[sel*/f = () => a * 2;/*]sel*/
        a = 10; Console.WriteLine(f()); }
}
