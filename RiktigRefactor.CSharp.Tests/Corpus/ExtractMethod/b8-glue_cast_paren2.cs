// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static int M(int a, int A) { return (A)/*[sel*/+(a * 2)/*]sel*/; } static void Main() { Console.WriteLine(M(3, 10)); } }
