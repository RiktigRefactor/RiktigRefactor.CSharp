// ATTACK sel Extracted
using System;
using System.Collections.Generic;
class P { static void Pr(object o) { Console.WriteLine("obj"); } static void Pr(int o) { Console.WriteLine("int"); }
    static void Main() { /*[sel*/var l = new List<dynamic> { 5 }; int c = l.Count;/*]sel*/ Pr(l[0]); } }
