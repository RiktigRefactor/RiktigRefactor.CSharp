// ATTACK a x:Point
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    public int /*@a*/Twice(int x) { return 2 * x; }
    static void Main() { Console.WriteLine(new P().Twice(3)); dynamic d = new P(); try { Console.WriteLine(d.Twice(4)); } catch (Exception e) { Console.WriteLine(e.GetType().Name); } }
}
