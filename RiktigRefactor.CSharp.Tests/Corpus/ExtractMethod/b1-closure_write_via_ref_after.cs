// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Bump(ref int x) { x += 5; }
    static void Main() { int a = 1; Func<int> f;
        /*[sel*/f = () => a * 2;/*]sel*/
        Bump(ref a); Console.WriteLine(f()); }
}
