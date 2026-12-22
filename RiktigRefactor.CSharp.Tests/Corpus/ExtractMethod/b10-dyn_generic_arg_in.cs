// ATTACK sel Extracted
using System;
using System.Collections.Generic;
class P { static void Pr(object o) { Console.WriteLine("obj"); } static void Pr(int o) { Console.WriteLine("int"); }
    static void Main() { var l = new List<dynamic> { 5 }; int c = 0; /*[sel*/c = l.Count;/*]sel*/ Pr(l[0]); Console.WriteLine(c); } }
