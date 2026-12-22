// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Collections.Generic;
class P
{
    static void Main()
    {
        int k = 1;
        Expression<Func<int, int>> e = x => /*[a*/x + 1/*]a*/;
        Console.WriteLine(e.Body.NodeType);
        Expression<Func<int, int>> e2 = x => /*[b*/x + k/*]b*/;
        Console.WriteLine(e2.Body.NodeType);
        var xs = new[] { 1, 2, 3 };
        var q = /*[c*/from x in xs where x > k select x/*]c*/;
        k = 2;
        Console.WriteLine(string.Join(",", q));
        var q2 = from x in xs where /*[d*/x > k/*]d*/ select x;
        Console.WriteLine(string.Join(",", q2));
        var q3 = from x in xs.AsQueryable() where /*[e*/x > 1/*]e*/ select x;
        Console.WriteLine(q3.Expression);
        var q4 = /*[f*/xs.Where(x => x > k)/*]f*/;
        k = 0;
        Console.WriteLine(string.Join(",", q4));
        /*[g*/IEnumerable<int> It() { yield return k; } var q5 = It();/*]g*/
        k = 7;
        Console.WriteLine(string.Join(",", q5));
    }
}
