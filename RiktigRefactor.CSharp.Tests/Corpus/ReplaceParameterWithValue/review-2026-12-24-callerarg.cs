// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string Twice(int /*@a*/x, [CallerArgumentExpression("x")] string n = "d") { return n; }
    static void Main() { Console.WriteLine(Twice(3)); }
}
