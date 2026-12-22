// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static bool M(bool a, bool b) { return a &/*[sel*/!b | a/*]sel*/; } static void Main() { Console.WriteLine(M(true, true)); } }
