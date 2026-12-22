// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() {
                    if (true) {
                        if (true) {
                            /*[sel*/string s = @"line1
        line2
                                line3";
                            Console.WriteLine(s);/*]sel*/
                        }
                    }
} }
