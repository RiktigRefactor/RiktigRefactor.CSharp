// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static void M(int n) { if (n == 0) {}else{/*[sel*/int z=n+1;/*]sel*/Console.WriteLine(z); } } static void Main() { M(0); M(1); } }
