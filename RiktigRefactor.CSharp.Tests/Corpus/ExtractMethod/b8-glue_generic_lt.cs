// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static bool M(int a, int b) { return a</*[sel*/(b + 1)/*]sel*/; } static void Main() { Console.WriteLine(M(1, 1)); } }
