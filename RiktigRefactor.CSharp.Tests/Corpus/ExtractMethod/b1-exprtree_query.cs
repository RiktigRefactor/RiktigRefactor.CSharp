// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Main() { int a = 3; var q = from x in new[] { 1, 5, 7 }.AsQueryable() where /*[sel*/x > a/*]sel*/ select x; Console.WriteLine(q.Expression.ToString().Contains("Extracted")); Console.WriteLine(q.Count()); }
}
