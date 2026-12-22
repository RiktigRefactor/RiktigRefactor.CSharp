// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void Main() { int a = 3; System.Linq.Expressions.Expression<Func<int, bool>> e = x => /*[sel*/x > a/*]sel*/; Console.WriteLine(e.ToString().Length > 0 ? e.Body.NodeType.ToString() : ""); }
}
