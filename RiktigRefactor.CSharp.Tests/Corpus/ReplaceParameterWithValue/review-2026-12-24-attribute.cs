// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class MyAttribute : Attribute { }
class P
{
    static int Twice([My] int /*@a*/x) { return 2 * x; }
    static void Main() { Console.WriteLine(Twice(3)); }
}
