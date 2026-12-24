// ATTACK a y,x
// ATTACK b y,x
// ATTACK c y,x
// ATTACK d y,x
using System;
class P
{
    static int f;
    static int Bump() => ++f;
    int g;
    int BumpG() => ++g;
    static string /*@a*/M(int x, int y) => x + "-" + y;
    static string ByRef(ref int a) => M(a, Bump());
    static string ByIn(in int a) => M(a, Bump());
    static string RefLocal() { ref int r = ref f; return M(r, Bump()); }
    string /*@b*/I(int x, int y) => x + "-" + y;
    string Field() => I(g, BumpG());
    string FieldThis() => I(this.g, BumpG());
    static string /*@c*/S(int x, int y) => x + "-" + y;
    static string Static() => S(f, Bump());
    static string /*@d*/L(int x, int y) => x + "-" + y;
    static string LocalFn() { int v = 0; int Inc() => ++v; return L(v, Inc()); }
    static string LocalFn2() { int v = 0; Func<int> inc = null; inc = () => v = v + 1; return L(v, inc()); }
    static void Main()
    {
        Console.WriteLine(ByRef(ref f));
        Console.WriteLine(ByIn(in f));
        Console.WriteLine(RefLocal());
        var p = new P();
        Console.WriteLine(p.Field());
        Console.WriteLine(p.FieldThis());
        Console.WriteLine(Static());
        Console.WriteLine(LocalFn());
        Console.WriteLine(LocalFn2());
    }
}
