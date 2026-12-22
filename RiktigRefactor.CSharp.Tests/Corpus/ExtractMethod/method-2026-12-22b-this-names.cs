// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
using System;
class P
{
    int f = 1;
    static int _s = 4;
    int Prop { get => field + f; set => field = /*[h*/value + f/*]h*/; }
    void M(object ob)
    {
        Func<P, int> g = @this => /*[a*/@this.f + f/*]a*/;
        Console.WriteLine(g(new P { f = 10 }));
        M2(ob); M3(ob);
        int _ = 3;
        /*[d*/_ = _ + f;/*]d*/
        Console.WriteLine(_);
        int @static = 2, @var = 3, @field = 5, @value = 6;
        Console.WriteLine(/*[e*/@static + @var + @field + @value + f/*]e*/);
        M4();
        int \u0061bc = 7;
        Console.WriteLine(/*[g*/abc + f/*]g*/);
        Prop = 1; Console.WriteLine(Prop);
    }
    void M2(object ob) { /*[b*/{ int @this = 5; Console.WriteLine(@this + f); }/*]b*/ }
    void M3(object ob) { /*[c*/if (ob is int @this) Console.WriteLine(@this + f);/*]c*/ }
    void M4() { P @this = new P { f = 100 }; Console.WriteLine(/*[f*/@this.f + f/*]f*/); }
    static void Main() { new P().M(5); }
}
