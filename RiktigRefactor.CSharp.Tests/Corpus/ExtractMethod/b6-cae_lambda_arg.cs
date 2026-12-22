// ATTACK sel Extracted --allow-delegate-identity-changes
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
static class K { public static string Ex(Func<int> self, [CallerArgumentExpression("self")] string e = "") => e; }
class P { static void Main() { int a = 1, b = 2;
                        if (a < b) {
                                /*[sel*/string s = K.Ex(() => {
                                       return 1;
                                });/*]sel*/
                                Console.WriteLine("[" + s + "]");
                        }
} }
