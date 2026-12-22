// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static int M(int x) { if (x > 0) return/*[sel*/(x + 1)/*]sel*/; return 0; } static void Main() { Console.WriteLine(M(5)); } }
