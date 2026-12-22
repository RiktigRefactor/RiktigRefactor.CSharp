// ATTACK sel Extracted
using System;
using System.Collections.Generic;
class P { static void Pr(object o) { Console.WriteLine("obj"); } static void Pr(int o) { Console.WriteLine("int"); }
    static dynamic Get() => 5;
    static void Main() { /*[sel*/Func<dynamic> f = Get; int c = 1;/*]sel*/ Pr(f()); } }
