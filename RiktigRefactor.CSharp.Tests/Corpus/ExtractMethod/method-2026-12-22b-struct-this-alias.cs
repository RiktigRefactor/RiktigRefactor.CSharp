// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
using System;
struct S
{
    public int x;
    public int M(Action a) => /*[a*/Run(a) + x/*]a*/;
    public readonly int N(Action a) => /*[b*/Run(a) + x/*]b*/;
    static int Run(Action a) { a(); return 0; }
    public int Q(Action a) { /*[c*/a(); Console.WriteLine(x);/*]c*/ return x; }
}
readonly struct RS(int v)
{
    public readonly int V = v;
    public int M(Action a) { /*[d*/a(); return V;/*]d*/ }
    public int N(Action a) { /*[e*/a(); Console.WriteLine(V);/*]e*/ return 0; }
}
class P
{
    static S fs;
    static RS frs = new RS(1);
    static void Main()
    {
        fs.x = 1;
        Console.WriteLine(fs.M(() => fs.x += 10));
        Console.WriteLine(fs.N(() => fs.x += 10));
        Console.WriteLine(fs.Q(() => fs.x += 10));
        Console.WriteLine(frs.M(() => frs = new RS(5)));
        Console.WriteLine(frs.N(() => frs = new RS(9)));
    }
}
