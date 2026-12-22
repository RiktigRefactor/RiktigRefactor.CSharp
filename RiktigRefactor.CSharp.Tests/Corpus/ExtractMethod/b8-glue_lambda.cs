// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static void Main() { Func<int, int> f = x =>/*[sel*/-x * 3/*]sel*/; Console.WriteLine(f(2)); } }
