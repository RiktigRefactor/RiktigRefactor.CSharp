// ATTACK label V
// ATTACK elif V
// ATTACK emb V
// ATTACK embelse V
// ATTACK caseLbl V
// ATTACK lamexpr V
// ATTACK exprbody V
// ATTACK foreachc V
// ATTACK decl2 V
// ATTACK lockv V
// ATTACK whilec V
// ATTACK forinit V
// ATTACK sw V
// ATTACK yieldr V
// ATTACK localfn V
// ATTACK outv V
// ATTACK labelloop V
using System;
using System.Collections.Generic;
static class Program
{
    static int T;
    static int Tick(string s) { Console.WriteLine("tick " + s); return ++T; }
    static bool Out(int a, out int r) { r = a + 1; return true; }
    static int Body()
        => Tick("a") + /*[exprbody*/Tick("b")/*]exprbody*/;
    static IEnumerable<int> It()
    {
        yield return Tick("y1") + /*[yieldr*/Tick("y2")/*]yieldr*/;
    }
    static void ElseIf(bool a)
    {
        if (a)
            Console.WriteLine("a");
        else if (/*[elif*/Tick("elif") > 0/*]elif*/)
            Console.WriteLine("b");
    }
    static void Emb(bool a)
    {
        if (a)
            Console.WriteLine(/*[emb*/Tick("emb")/*]emb*/);
        else
            Console.WriteLine(/*[embelse*/Tick("embelse")/*]embelse*/);
    }
    static void Main()
    {
        int n = 0;
        goto L;
    L:
        Console.WriteLine(/*[label*/Tick("x")/*]label*/ + n);
        n++;
        if (n < 3) goto L;
        int j = 0;
    M:
        Console.WriteLine(/*[labelloop*/j * 2/*]labelloop*/);
        j++;
        if (j < 3) goto M;
        ElseIf(true); ElseIf(false); Emb(true); Emb(false);
        switch (n)
        {
            case 3:
                Console.WriteLine(/*[caseLbl*/Tick("case")/*]caseLbl*/);
                break;
            default:
                break;
        }
        Func<int, int> f = x =>
        {
            return x + /*[lamexpr*/Tick("lam")/*]lamexpr*/;
        };
        Console.WriteLine("before f"); Console.WriteLine(f(1) + f(2));
        Console.WriteLine(Body());
        foreach (var y in It()) Console.WriteLine(y);
        foreach (var c in new[] { Tick("f1"), /*[foreachc*/Tick("f2")/*]foreachc*/ }) Console.WriteLine(c);
        int d1 = Tick("d1"), d2 = /*[decl2*/Tick("d2")/*]decl2*/;
        lock (new object[] { Tick("l1"), /*[lockv*/Tick("l2")/*]lockv*/ }) { }
        int w = 0;
        while (w < /*[whilec*/Tick("w") - 100/*]whilec*/)
            w++;
        for (int i = /*[forinit*/Tick("for")/*]forinit*/; i < 0; i++)
        {
        }
        switch (Tick("s1") + /*[sw*/Tick("s2")/*]sw*/) { default: break; }
        int Local()
        {
            return Tick("lf1") - /*[localfn*/Tick("lf2")/*]localfn*/;
        }
        Console.WriteLine("before local"); Console.WriteLine(Local());
        if (Out(Tick("o"), out var r) & /*[outv*/r > 0/*]outv*/) Console.WriteLine(r);
        Console.WriteLine(d1 + d2);
    }
}
