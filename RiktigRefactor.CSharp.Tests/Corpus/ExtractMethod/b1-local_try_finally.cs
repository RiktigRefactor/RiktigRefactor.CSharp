// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Throw() { throw new Exception("boom"); }
    static void M() { int a = 0; try { /*[sel*/a = 5; Throw();/*]sel*/ } finally { Console.WriteLine(a); } }
    static void Main() { try { M(); } catch (Exception e) { Console.WriteLine(e.Message); } }
}
