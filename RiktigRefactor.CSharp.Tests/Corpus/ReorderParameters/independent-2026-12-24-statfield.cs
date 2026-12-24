// ATTACK a y,x
// ATTACK b y,x
using System;
static class Lazy1 { public static int V = Init(); static int Init() { Console.WriteLine("init1"); return 1; } }
static class Lazy2 { public static readonly int V = Init(); static Lazy2() { } static int Init() { Console.WriteLine("init2"); return 2; } }
class P
{
    static int own = 3;
    static string /*@a*/M(int x, int y) => x + "-" + y;
    static string /*@b*/N(int x, int y) => x + "-" + y;
    static int Say() { Console.WriteLine("say"); return 0; }
    static void Main()
    {
        Console.WriteLine(M(Lazy2.V, Say()));
        Console.WriteLine(N(Lazy1.V, own));
    }
}
