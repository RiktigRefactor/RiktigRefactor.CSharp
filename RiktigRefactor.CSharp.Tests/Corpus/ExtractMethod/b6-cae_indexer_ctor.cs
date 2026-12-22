// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
class Q { public string e; public Q(int v, [CallerArgumentExpression("v")] string e = "") { this.e = e; } public string this[int i, [CallerArgumentExpression("i")] string e = ""] => e; }
class P { static void Main() { int a = 1, b = 2;
                        if (a < b) {
                                /*[sel*/var q = new Q(a +
                                    b); string s = q[a
                        - b];/*]sel*/
                                Console.WriteLine(q.e + "|" + s);
                        }
} }
