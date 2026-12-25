// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        int big = int.MaxValue;
        checked { /*@a*/if (true) { try { Console.WriteLine(big + 1); } catch (OverflowException) { Console.WriteLine("o"); } } }
        /*@b*/if (true) checked { try { Console.WriteLine(big + 1); } catch (OverflowException) { Console.WriteLine("o"); } }
        /*@c*/if (true) { Span<int> s = stackalloc int[2]; Console.WriteLine(s.Length); }
        /*@d*/if (true) lock (new object()) Console.WriteLine("l");
        /*@e*/if (true) foreach (var (a, b) in new[] { (1, 2) }) Console.WriteLine(a + b);
        foreach (var (a, b) in new[] { (3, 4) }) Console.WriteLine(a + b);
        /*@f*/if (true) { var q = from z in new[] { 1, 2 } let w = z * 2 select w; Console.WriteLine(q.Sum()); }
        /*@g*/if (true) { Console.WriteLine((from z in new[] { 1, 2 } let big2 = z * 2 select big2).Sum()); }
    }
}
