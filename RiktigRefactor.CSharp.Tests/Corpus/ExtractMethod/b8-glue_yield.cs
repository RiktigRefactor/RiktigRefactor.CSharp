// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static IEnumerable<int> M(int x) { yield return/*[sel*/(x + 1)/*]sel*/; } static void Main() { Console.WriteLine(M(1).First()); } }
