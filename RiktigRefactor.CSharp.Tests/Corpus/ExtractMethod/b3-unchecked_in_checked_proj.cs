// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { int a = int.MaxValue; int b = 1;
    unchecked { checked { int r = unchecked(/*[sel*/a + b/*]sel*/); Console.WriteLine(r); } } } }
