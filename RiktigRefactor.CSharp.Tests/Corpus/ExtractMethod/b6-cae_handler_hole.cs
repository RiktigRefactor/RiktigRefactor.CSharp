// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
[InterpolatedStringHandler] ref struct H { public string s; public H(int l, int f) { s = ""; } public void AppendLiteral(string x) { } public void AppendFormatted<T>(T t, [CallerArgumentExpression("t")] string e = "") { s += "[" + e + "]"; } }
class P { static string Use(H h) => h.s; static void Main() { int a = 1, b = 2;
                        if (a < b) {
                                /*[sel*/string s = Use($"{a +
                                    b
                         }");/*]sel*/
                                Console.WriteLine(s);
                        }
} }
