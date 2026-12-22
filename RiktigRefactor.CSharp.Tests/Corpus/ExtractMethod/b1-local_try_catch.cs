// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Throw() { throw new Exception("boom"); }
    static void Main() { int a = 0; try { /*[sel*/a = 5; Throw();/*]sel*/ } catch (Exception e) { Console.WriteLine(e.Message); } Console.WriteLine(a); }
}
