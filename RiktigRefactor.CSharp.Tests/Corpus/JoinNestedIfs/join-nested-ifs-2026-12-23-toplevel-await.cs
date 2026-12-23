// ATTACK a -
// ATTACK b -
using System;
using System.Threading.Tasks;
for (X.i = 0; X.i < 4; X.i++)
{
    /*@a*/if (await Task.FromResult(X.A()))
    {
        if (X.Try(out var v))
        {
            Console.WriteLine("body " + v);
        }
    }
}
X.i = 3;
/*@b*/if (X.A())
    if (await Task.FromResult(X.B()))
        return 3 - X.i;
return 1 - 1;
static class X
{
    public static int i;
    public static bool A() { System.Console.Write("A "); return (i & 1) != 0; }
    public static bool B() { System.Console.Write("B "); return (i & 2) != 0; }
    public static bool Try(out int v) { v = i; return i > 1; }
}
