// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Throw() { throw new Exception("boom"); }
    static void Main() { int a = 0; try { /*[sel*/a = 5; Throw();/*]sel*/ } catch (Exception e) when (a == 5) { Console.WriteLine("filtered " + e.Message); } catch { Console.WriteLine("unfiltered"); } }
}
