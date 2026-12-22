// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static int[] M(int x) { return new int[]{/*[sel*/x + 1/*]sel*/}; } static void Main() { Console.WriteLine(M(5)[0]); } }
