// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static string M(int x) { return/*[sel*/"v" + x/*]sel*/; } static void Main() { Console.WriteLine(M(5)); } }
