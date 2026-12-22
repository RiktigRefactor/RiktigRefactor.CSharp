// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
// ATTACK i Extracted
// ATTACK j Extracted
using System;
struct S
{
    public int x;
    public void Inc() => x++;
    public int P => x++;
    public override string ToString() => "S" + x++;
}
class C
{
    readonly S s;
    readonly S s2;
    readonly (S a, int b) t;
    readonly S? n = new S();
    static readonly S ss;
    readonly S s3;
    public int Q { init { /*[g*/s3.Inc();/*]g*/ Console.WriteLine("init " + s3.x + value); } }
    static C()
    {
        /*[a*/ss.Inc();/*]a*/
        Console.WriteLine(/*[b*/ss.P/*]b*/);
        Console.WriteLine(ss.x);
    }
    public C()
    {
        /*[c*/s.Inc();/*]c*/
        Console.WriteLine(s.x);
        Console.WriteLine(/*[d*/s.P + s.ToString()/*]d*/);
        Console.WriteLine(s.x);
        /*[e*/t.a.Inc(); Console.WriteLine(t.a.x);/*]e*/
        Console.WriteLine(/*[f*/n.ToString()/*]f*/);
        Console.WriteLine(n.Value.x);
        /*[h*/s2.Inc(); Console.WriteLine(s2.x);/*]h*/
        Console.WriteLine(/*[i*/s2 is { P: 1 }/*]i*/);
        Console.WriteLine(s2.x);
        /*[j*/Console.WriteLine($"{s2.P}{s2.P}");/*]j*/
    }
}
class P { static void Main() { var c = new C { Q = 1 }; } }
