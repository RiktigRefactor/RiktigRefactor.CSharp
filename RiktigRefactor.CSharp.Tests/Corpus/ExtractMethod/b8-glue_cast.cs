// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static long M(int a) { return (long)/*[sel*/-a * 2/*]sel*/; } static void Main() { Console.WriteLine(M(3)); } }
