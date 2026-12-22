// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
static class K { public static string Ex(string self, [CallerArgumentExpression("self")] string e = "") => e; }
class P { static void Main() { int a = 1, b = 2;
                        if (a < b) {
                                /*[sel*/string s = K.Ex(@"x
                                           y");/*]sel*/
                                Console.WriteLine("[" + s + "]");
                        }
} }
