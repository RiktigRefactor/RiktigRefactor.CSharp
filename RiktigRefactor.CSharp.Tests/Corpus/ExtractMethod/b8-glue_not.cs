// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static bool M(bool x, bool y) { return/*[sel*/!x & y/*]sel*/; } static void Main() { Console.WriteLine(M(false, true)); } }
