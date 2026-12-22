// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { int a = 1;
        /*[sel*/a++; /* multi
   line comment with "quote and @"
                */ Console.WriteLine(@"q
   r" + a);/*]sel*/
} }
