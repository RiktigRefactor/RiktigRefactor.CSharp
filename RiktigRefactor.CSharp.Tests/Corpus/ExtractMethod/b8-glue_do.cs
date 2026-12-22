// ATTACK sel Foo
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static int don; static void M(int n) { do/*[sel*/++n;/*]sel*/while (n < 3); Console.WriteLine(n + " " + don); } static void Main() { M(0); } }
