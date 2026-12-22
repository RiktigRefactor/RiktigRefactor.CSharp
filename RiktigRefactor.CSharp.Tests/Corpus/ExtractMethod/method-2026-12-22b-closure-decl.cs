// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
using System;
using System.Collections.Generic;
class P
{
    static Action? sact;
    static List<Func<int>> fs = new();
    static void Main()
    {
        /*[a*/int z = 1; Action inc = () => z++;/*]a*/
        inc(); Console.WriteLine(z);
        /*[b*/int y = 1; Func<int> g = () => y;/*]b*/
        y = 5; Console.WriteLine(g());
        /*[c*/int w = 1; sact = () => w++;/*]c*/
        sact(); Console.WriteLine(w);
        /*[d*/int v = 1; fs.Add(() => v);/*]d*/
        v = 9; Console.WriteLine(fs[0]());
        Action? outer = null;
        /*[e*/int u = 1; outer = () => u += 10;/*]e*/
        outer(); Console.WriteLine(u);
        /*[f*/int t = 1; int L() => t; fs.Add(L);/*]f*/
        t = 7; Console.WriteLine(fs[1]());
        /*[g*/var box = new int[1]; Action ib = () => box[0]++;/*]g*/
        ib(); Console.WriteLine(box[0]);
        /*[h*/int s = 1; Func<int> gs = () => s; s = 2;/*]h*/
        Console.WriteLine(gs() + s);
    }
}
