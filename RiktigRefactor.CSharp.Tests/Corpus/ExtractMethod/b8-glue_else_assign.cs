// ATTACK sel Foo
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static int elsen; static void M(int n, bool c) { if (c) Console.WriteLine("then"); else/*[sel*/++n;/*]sel*/ Console.WriteLine(n + " " + elsen); } static void Main() { M(5, true); M(6, false); } }
