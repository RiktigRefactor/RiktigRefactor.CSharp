// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
using System;
class P
{
    int f = 3;
    static int Twice(int x) => 2 * x;
    int Inst(int x) => x + f;
    static void Main()
    {
        var count = 1;
        Console.WriteLine(/*[a*/Twice(count)/*]a*/);
        int y = 5;
        /*[b*/y += count; count = y * 2;/*]b*/
        Console.WriteLine(y + " " + count);
        var p = new P();
        Console.WriteLine(p.M(4));
        /*[c*/int z = y + 1; Console.WriteLine(z);/*]c*/
        Console.WriteLine(z);
    }
    int M(int a)
    {
        var r = /*[d*/Inst(a) + f/*]d*/;
        /*[e*/f = r; a++;/*]e*/
        return r + a + f;
    }
}
