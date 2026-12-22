// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { int a = 3;
                    if (true) {
                            string s = /*[sel*/@"x
          y
                                            z" + a/*]sel*/;
                            Console.WriteLine(s);
                    }
} }
