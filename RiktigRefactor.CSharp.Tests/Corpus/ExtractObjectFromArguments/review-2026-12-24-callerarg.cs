// ATTACK a x:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string /*@a*/Twice(int x, [CallerArgumentExpression("x")] string n = "d") { return n; }
    static void Main() { Console.WriteLine(Twice(3)); }
}
