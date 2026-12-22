// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
static class K { public static void Check(bool c, [CallerArgumentExpression("c")] string e = "") { Console.WriteLine("[" + e + "]"); }
  public static string Me([CallerMemberName] string m = "") => m; }
class P { static void Main() { int a = 1, b = 2;
                        if (a < b) {
                            if (a < b) {
                                /*[sel*/K.Check(a <
                                    b
                         && b > 0);/*]sel*/
                            }
                        }
} }
