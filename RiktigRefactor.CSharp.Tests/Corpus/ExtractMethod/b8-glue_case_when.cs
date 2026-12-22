// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static int M(object o, int a) { switch (o) { case int k when/*[sel*/(k > a)/*]sel*/: return 1; default: return 0; } } static void Main() { Console.WriteLine(M(5, 1)); } }
