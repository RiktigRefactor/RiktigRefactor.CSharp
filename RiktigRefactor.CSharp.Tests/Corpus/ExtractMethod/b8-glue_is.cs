// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static bool M(int x, int y) { return y is/*[sel*/(1 + 2)/*]sel*/; } static void Main() { Console.WriteLine(M(1, 3)); } }
