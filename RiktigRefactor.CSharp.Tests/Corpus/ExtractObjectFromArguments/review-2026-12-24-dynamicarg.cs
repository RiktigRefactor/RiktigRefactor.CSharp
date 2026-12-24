// ATTACK a x:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    public static int /*@a*/Twice(int x) { return 2 * x; }
    static void Main() { Console.WriteLine(Twice(3)); dynamic d = 4; try { Console.WriteLine(Twice(d)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); } }
}
