// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Throw() { throw new Exception("boom"); }
    static void M(ref int r) { /*[sel*/r = 5; Throw();/*]sel*/ }
    static void Main() { int v = -1; try { M(ref v); } catch (Exception e) { Console.WriteLine(e.Message); } Console.WriteLine(v); }
}
