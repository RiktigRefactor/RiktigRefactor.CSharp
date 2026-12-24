// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    string ToString(int /*@a*/x) { return "f" + x; }
    static void Main() { Console.WriteLine(new P().ToString(3)); Console.WriteLine(new P()); }
}
