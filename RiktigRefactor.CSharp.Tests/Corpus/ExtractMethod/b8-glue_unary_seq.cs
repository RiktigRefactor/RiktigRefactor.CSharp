// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static int M(int a) { return -/*[sel*/-a - 1/*]sel*/; } static void Main() { Console.WriteLine(M(3)); } }
