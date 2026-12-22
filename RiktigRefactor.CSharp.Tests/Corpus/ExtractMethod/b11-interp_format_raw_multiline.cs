// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static void Main() { int a = 5; var d = new DateTime(2020, 1, 2);
                        if (a > 0) {
                                /*[sel*/string s = $"""
                                    {d:yyyy
                                MM}|{a,
      4}
                                    """;/*]sel*/
                                Console.WriteLine("[" + s + "]");
                        }
} }
