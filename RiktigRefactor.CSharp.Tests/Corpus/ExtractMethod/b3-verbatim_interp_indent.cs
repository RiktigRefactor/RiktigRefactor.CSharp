// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { int a = 3;
                    if (true) {
                            /*[sel*/string s = $@"x {a}
          y
                                            z";
                            Console.WriteLine(s);/*]sel*/
                    }
} }
