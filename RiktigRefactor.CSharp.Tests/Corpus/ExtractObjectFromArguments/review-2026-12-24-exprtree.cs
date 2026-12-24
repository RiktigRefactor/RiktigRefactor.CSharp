// ATTACK a x:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    public static int /*@a*/Twice(int x) { return 2 * x; }
    static void Main() { System.Linq.Expressions.Expression<Func<int>> e = () => Twice(3); Console.WriteLine(e); }
}
