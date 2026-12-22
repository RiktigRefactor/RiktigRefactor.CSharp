// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
unsafe class P { static int M(int a, int* p) { return a */*[sel*/(*p + 1)/*]sel*/; } static void Main() { int z = 4; Console.WriteLine(M(3, &z)); } }
