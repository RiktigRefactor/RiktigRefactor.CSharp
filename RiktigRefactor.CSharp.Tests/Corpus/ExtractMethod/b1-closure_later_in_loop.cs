// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Main() { Action? prev = null; int a = 0;
        for (int i = 0; i < 3; i++) { /*[sel*/prev?.Invoke(); Console.WriteLine(a);/*]sel*/ prev = () => a++; } }
}
