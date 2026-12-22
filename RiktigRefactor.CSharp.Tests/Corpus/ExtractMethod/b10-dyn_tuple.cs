// ATTACK sel Extracted
using System;
using System.Collections.Generic;
class P { static void Pr(object o) { Console.WriteLine("obj"); } static void Pr(int o) { Console.WriteLine("int"); }
    static (dynamic, int) Get() => (5, 1);
    static void Main() { /*[sel*/var t = Get(); int c = t.Item2;/*]sel*/ Pr(t.Item1); } }
