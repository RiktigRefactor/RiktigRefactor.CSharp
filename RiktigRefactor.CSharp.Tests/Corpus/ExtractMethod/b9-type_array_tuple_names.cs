// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static void Main() { (int key, string val)[]?[] x = { new[] { (1, "a") } }; /*[sel*/var y = x[0]![0]; var z = x;/*]sel*/ Console.WriteLine(y.key + y.val + z[0]![0].val); } }
