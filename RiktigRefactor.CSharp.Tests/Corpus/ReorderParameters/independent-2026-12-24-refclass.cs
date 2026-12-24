// ATTACK a y,x
// ATTACK b y,x
using System;
class C { public int F; }
struct St { public int F; }
class P
{
    static string /*@a*/M(ref int x, C y) { x = 9; return "" + y.F; }
    static string /*@b*/N(ref int x, int[] y) { x = 9; return "" + y[0]; }
    static void Main()
    {
        var c = new C();
        var old = c;
        Console.WriteLine(M(ref c.F, c = new C()) + old.F + c.F);
        var a = new int[1];
        var olda = a;
        Console.WriteLine(N(ref a[0], a = new int[1]) + olda[0] + a[0]);
    }
}
