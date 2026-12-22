// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static void M(int n) { {}/*[sel*/++n;/*]sel*/Console.WriteLine(n); } static void Main() { M(0); } }
